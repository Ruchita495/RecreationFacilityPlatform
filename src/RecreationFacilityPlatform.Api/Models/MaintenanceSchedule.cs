namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A recurring maintenance PLAN for an asset - e.g. "Replace pool filter every 90 days".
/// This does not represent a single job; it's the rule that spawns WorkOrders
/// (see MaintenanceDueWorkOrderGenerator) when a job comes due.
/// </summary>
public class MaintenanceSchedule
{
    public int Id { get; set; }

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    public string TaskName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public MaintenanceFrequency FrequencyType { get; set; }

    /// <summary>Used when FrequencyType == Custom; number of days between occurrences.</summary>
    public int? CustomIntervalDays { get; set; }

    public DateTime? LastCompletedDate { get; set; }
    public DateTime NextDueDate { get; set; }

    public string? AssignedTeam { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    /// <summary>Translates the frequency enum into an actual day count.</summary>
    public int IntervalInDays() => FrequencyType switch
    {
        MaintenanceFrequency.Daily => 1,
        MaintenanceFrequency.Weekly => 7,
        MaintenanceFrequency.Monthly => 30,
        MaintenanceFrequency.Quarterly => 91,
        MaintenanceFrequency.SemiAnnually => 182,
        MaintenanceFrequency.Annually => 365,
        MaintenanceFrequency.Custom => CustomIntervalDays ?? 30,
        _ => 30
    };
}
