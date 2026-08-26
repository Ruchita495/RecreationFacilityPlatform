namespace RecreationFacilityPlatform.Api.Models;

/// <summary>
/// A single physical piece of equipment the facility tracks - a treadmill, an HVAC
/// unit, a pool pump, a playground structure, etc. This is the hub every other
/// module (maintenance, inspections) hangs off of.
/// </summary>
public class Asset
{
    public int Id { get; set; }

    /// <summary>Human-friendly unique code printed on the physical asset tag, e.g. "HVAC-0042".</summary>
    public string AssetTag { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public AssetCategory? Category { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateTime? InstallDate { get; set; }
    public DateTime? WarrantyExpirationDate { get; set; }
    public int? ExpectedLifespanYears { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Active;
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();

    /// <summary>Simple, useful-in-real-life computed value: is this asset past its expected lifespan?</summary>
    public bool IsPastExpectedLifespan() =>
        ExpectedLifespanYears.HasValue && InstallDate.HasValue &&
        InstallDate.Value.AddYears(ExpectedLifespanYears.Value) < DateTime.UtcNow;
}
