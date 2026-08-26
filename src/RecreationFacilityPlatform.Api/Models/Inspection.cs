namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// One completed (or in-progress) inspection event for a single asset, filled out
/// against a template's checklist.
/// </summary>
public class Inspection
{
    public int Id { get; set; }

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    public int InspectionTemplateId { get; set; }
    public InspectionTemplate? InspectionTemplate { get; set; }

    public string InspectorName { get; set; } = string.Empty;
    public DateTime InspectionDate { get; set; } = DateTime.UtcNow;

    public InspectionResult OverallResult { get; set; }
    public string? Notes { get; set; }
    public DateTime? NextInspectionDueDate { get; set; }

    public ICollection<InspectionResultItem> ResultItems { get; set; } = new List<InspectionResultItem>();
}

/// <summary>The answer to one checklist item within a specific inspection.</summary>
public class InspectionResultItem
{
    public int Id { get; set; }

    public int InspectionId { get; set; }
    public Inspection? Inspection { get; set; }

    public int InspectionTemplateItemId { get; set; }
    public InspectionTemplateItem? InspectionTemplateItem { get; set; }

    public ChecklistItemResult Result { get; set; }
    public string? Comments { get; set; }
}
