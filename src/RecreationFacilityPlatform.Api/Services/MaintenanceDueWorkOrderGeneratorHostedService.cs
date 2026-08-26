namespace RecreationFacilityPlatform.Api.Services;

/// <summary>
/// Runs in the background for as long as the API is running. Every few hours it wakes
/// up, asks IMaintenanceService to check every active MaintenanceSchedule, and opens a
/// WorkOrder for anything that's come due. This is what makes maintenance "preventative"
/// instead of relying on someone remembering to check a spreadsheet.
///
/// You can also trigger this manually via POST /api/maintenance/generate-due-workorders
/// for demos/testing, instead of waiting for the timer.
/// </summary>
public class MaintenanceDueWorkOrderGeneratorHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MaintenanceDueWorkOrderGeneratorHostedService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    public MaintenanceDueWorkOrderGeneratorHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<MaintenanceDueWorkOrderGeneratorHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var maintenanceService = scope.ServiceProvider.GetRequiredService<IMaintenanceService>();
                var created = await maintenanceService.GenerateDueWorkOrdersAsync();

                if (created > 0)
                    _logger.LogInformation("Generated {Count} work order(s) from due maintenance schedules.", created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed while generating due maintenance work orders.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
