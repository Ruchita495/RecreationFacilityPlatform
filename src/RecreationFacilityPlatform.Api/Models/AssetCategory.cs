namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// Groups assets by type - e.g. "HVAC", "Fitness Equipment", "Pool Equipment", "Playground".
/// Inspection templates are attached to a category so every asset of that type
/// gets the same checklist.
/// </summary>
public class AssetCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<InspectionTemplate> InspectionTemplates { get; set; } = new List<InspectionTemplate>();
}
