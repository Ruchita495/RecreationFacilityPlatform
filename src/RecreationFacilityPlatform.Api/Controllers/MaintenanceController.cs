using Microsoft.AspNetCore.Mvc;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;
using RecreationFacilityPlatform.Api.Services;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/maintenance")]
public class MaintenanceController : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService;
    public MaintenanceController(IMaintenanceService maintenanceService) => _maintenanceService = maintenanceService;

    [HttpGet("schedules")]
    public async Task<ActionResult<List<MaintenanceScheduleDto>>> GetSchedules([FromQuery] int? assetId)
        => Ok(await _maintenanceService.GetSchedulesAsync(assetId));

    /// <summary>Define a new recurring preventative-maintenance plan for an asset.</summary>
    [HttpPost("schedules")]
    public async Task<ActionResult> CreateSchedule(CreateMaintenanceScheduleDto dto)
    {
        var schedule = await _maintenanceService.CreateScheduleAsync(dto);
        return CreatedAtAction(nameof(GetSchedules), new { assetId = schedule.AssetId }, schedule);
    }

    [HttpGet("workorders")]
    public async Task<ActionResult<List<WorkOrderDto>>> GetWorkOrders(
        [FromQuery] WorkOrderStatus? status, [FromQuery] bool overdueOnly = false)
        => Ok(await _maintenanceService.GetWorkOrdersAsync(status, overdueOnly));

    /// <summary>Create an ad hoc work order not tied to a recurring schedule (e.g. "pump is leaking now").</summary>
    [HttpPost("workorders")]
    public async Task<ActionResult> CreateWorkOrder(CreateWorkOrderDto dto)
    {
        var workOrder = await _maintenanceService.CreateWorkOrderAsync(dto);
        return CreatedAtAction(nameof(GetWorkOrders), null, workOrder);
    }

    [HttpPost("workorders/{id:int}/complete")]
    public async Task<ActionResult> CompleteWorkOrder(int id, CompleteWorkOrderDto dto)
    {
        var completed = await _maintenanceService.CompleteWorkOrderAsync(id, dto);
        return completed ? NoContent() : NotFound();
    }

    /// <summary>
    /// Manually triggers the same logic the background job runs every 6 hours: scans
    /// schedules and opens work orders for anything due. Handy for demos/testing so you
    /// don't have to wait for the timer.
    /// </summary>
    [HttpPost("generate-due-workorders")]
    public async Task<ActionResult> GenerateDueWorkOrders()
    {
        var created = await _maintenanceService.GenerateDueWorkOrdersAsync();
        return Ok(new { workOrdersCreated = created });
    }
}
