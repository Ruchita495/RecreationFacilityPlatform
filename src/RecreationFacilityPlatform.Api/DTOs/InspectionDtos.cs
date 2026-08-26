using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.DTOs;

public record InspectionTemplateItemDto(int Id, string ItemDescription, int SortOrder);

public record InspectionTemplateDto(
    int Id,
    string Name,
    int AssetCategoryId,
    List<InspectionTemplateItemDto> Items
);

public record InspectionResultItemDto(
    int InspectionTemplateItemId,
    string ItemDescription,
    ChecklistItemResult Result,
    string? Comments
);

public record InspectionDto(
    int Id,
    int AssetId,
    string AssetName,
    string TemplateName,
    string InspectorName,
    DateTime InspectionDate,
    InspectionResult OverallResult,
    string? Notes,
    List<InspectionResultItemDto> ResultItems
);

public class SubmitInspectionResultItemDto
{
    public int InspectionTemplateItemId { get; set; }
    public ChecklistItemResult Result { get; set; }
    public string? Comments { get; set; }
}

public class SubmitInspectionDto
{
    public int AssetId { get; set; }
    public int InspectionTemplateId { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public DateTime? InspectionDate { get; set; }
    public string? Notes { get; set; }
    public DateTime? NextInspectionDueDate { get; set; }
    public List<SubmitInspectionResultItemDto> ResultItems { get; set; } = new();
}
