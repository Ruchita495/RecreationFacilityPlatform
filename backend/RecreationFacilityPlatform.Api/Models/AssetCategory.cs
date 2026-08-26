namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A classification for assets, e.g. HVAC, Pool Equipment, Fitness Equipment.
/// </summary>
public class AssetCategory
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
