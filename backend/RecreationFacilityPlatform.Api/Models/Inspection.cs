namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A completed inspection event for a single asset, made up of one or more
/// checklist items.
/// </summary>
public class Inspection
{
    public int InspectionId { get; set; }

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    public string InspectorName { get; set; } = string.Empty;
    public string InspectionType { get; set; } = Models.InspectionType.Routine;
    public DateTime InspectionDate { get; set; } = DateTime.UtcNow;
    public string OverallResult { get; set; } = Models.InspectionResult.Pass;
    public string? Notes { get; set; }
    public DateOnly? NextInspectionDue { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<InspectionChecklistItem> ChecklistItems { get; set; } = new List<InspectionChecklistItem>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

/// <summary>
/// One line item on an inspection checklist, e.g. "Check for visible corrosion".
/// </summary>
public class InspectionChecklistItem
{
    public int ChecklistItemId { get; set; }

    public int InspectionId { get; set; }
    public Inspection? Inspection { get; set; }

    public string ItemDescription { get; set; } = string.Empty;
    public bool Passed { get; set; } = true;
    public string? Comments { get; set; }
}
