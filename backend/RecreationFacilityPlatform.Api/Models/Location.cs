namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A physical facility or area that owns assets (e.g. a pool, gym, arena, or park).
/// </summary>
public class Location
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string LocationType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
