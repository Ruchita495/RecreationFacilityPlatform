namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A reusable checklist definition for a category of asset - e.g. every "Playground"
/// asset gets inspected against the same set of safety checkpoints. Defining this
/// once and reusing it is what keeps inspections consistent and comparable over time.
/// </summary>
public class InspectionTemplate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int AssetCategoryId { get; set; }
    public AssetCategory? AssetCategory { get; set; }

    public ICollection<InspectionTemplateItem> Items { get; set; } = new List<InspectionTemplateItem>();
    public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
}

/// <summary>A single checkpoint on a template, e.g. "Guardrails secure and undamaged".</summary>
public class InspectionTemplateItem
{
    public int Id { get; set; }

    public int InspectionTemplateId { get; set; }
    public InspectionTemplate? InspectionTemplate { get; set; }

    public string ItemDescription { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
