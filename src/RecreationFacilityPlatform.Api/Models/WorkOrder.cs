namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A single, concrete unit of maintenance work - either auto-generated from a
/// MaintenanceSchedule when it comes due, or created ad hoc (e.g. "pump is leaking,
/// fix it now"). This is what a maintenance tech actually sees on their task list.
/// </summary>
public class WorkOrder
{
    public int Id { get; set; }

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    /// <summary>Null when this work order was created ad hoc, not from a recurring schedule.</summary>
    public int? MaintenanceScheduleId { get; set; }
    public MaintenanceSchedule? MaintenanceSchedule { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;

    public DateTime DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string? AssignedTo { get; set; }
    public string? CompletionNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
