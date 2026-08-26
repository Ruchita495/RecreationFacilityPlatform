using System.ComponentModel.DataAnnotations;

namespace RecreationFacilityPlatform.Api.DTOs;

public class ChecklistItemDto
{
    public int ChecklistItemId { get; set; }
    [Required, MaxLength(300)]
    public string ItemDescription { get; set; } = string.Empty;
    public bool Passed { get; set; } = true;
    public string? Comments { get; set; }
}

public class InspectionReadDto
{
    public int InspectionId { get; set; }
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetTag { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public DateTime InspectionDate { get; set; }
    public string OverallResult { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateOnly? NextInspectionDue { get; set; }
    public List<ChecklistItemDto> ChecklistItems { get; set; } = new();
}

public class InspectionCreateDto
{
    [Required]
    public int AssetId { get; set; }

    [Required, MaxLength(150)]
    public string InspectorName { get; set; } = string.Empty;

    [Required]
    public string InspectionType { get; set; } = Models.InspectionType.Routine;

    public DateTime? InspectionDate { get; set; }

    [Required]
    public string OverallResult { get; set; } = Models.InspectionResult.Pass;

    public string? Notes { get; set; }
    public DateOnly? NextInspectionDue { get; set; }

    public List<ChecklistItemDto> ChecklistItems { get; set; } = new();

    // If true, and OverallResult is Fail/NeedsAttention, the API will
    // automatically create a linked WorkOrder in one call.
    public bool CreateWorkOrderIfNeeded { get; set; } = false;
}
