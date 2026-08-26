namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A task to repair, service, or maintain an asset - optionally raised
/// directly from a failed/needs-attention inspection.
/// </summary>
public class WorkOrder
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNumber { get; set; } = string.Empty;  // e.g. WO-2026-0001

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    public int? RelatedInspectionId { get; set; }
    public Inspection? RelatedInspection { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string Priority { get; set; } = WorkOrderPriority.Medium;
    public string Status { get; set; } = Models.WorkOrderStatus.Open;

    public string? AssignedTo { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }
}
