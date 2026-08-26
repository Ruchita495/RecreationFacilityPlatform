namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A physical piece of equipment tracked by the platform: a pump, treadmill,
/// HVAC unit, playground structure, etc.
/// </summary>
public class Asset
{
    public int AssetId { get; set; }

    public string AssetTag { get; set; } = string.Empty;   // human-friendly code, e.g. HVAC-0007
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public AssetCategory? Category { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }

    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateOnly? WarrantyExpiryDate { get; set; }

    public string Status { get; set; } = AssetStatus.Active;

    public DateOnly? InstalledDate { get; set; }
    public int? ExpectedLifeYears { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
