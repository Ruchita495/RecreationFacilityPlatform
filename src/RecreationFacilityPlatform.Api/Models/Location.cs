namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A physical place an asset lives - e.g. "Main Pool - Pump Room", "Gymnasium A".
/// </summary>
public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public string? Zone { get; set; }
    public string? Description { get; set; }

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
