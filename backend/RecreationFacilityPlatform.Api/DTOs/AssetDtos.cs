using System.ComponentModel.DataAnnotations;

namespace RecreationFacilityPlatform.Api.DTOs;

// DTOs (Data Transfer Objects) shape exactly what goes over the wire to/from
// the frontend. We never return EF entities directly - this avoids exposing
// internal fields and prevents circular-reference JSON errors.

public class AssetReadDto
{
    public int AssetId { get; set; }
    public string AssetTag { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateOnly? WarrantyExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateOnly? InstalledDate { get; set; }
    public int? ExpectedLifeYears { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // small convenience fields the frontend likes to have pre-computed
    public int OpenWorkOrderCount { get; set; }
    public DateTime? LastInspectionDate { get; set; }
}

public class AssetCreateDto
{
    [Required, MaxLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int LocationId { get; set; }

    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateOnly? WarrantyExpiryDate { get; set; }
    public DateOnly? InstalledDate { get; set; }
    public int? ExpectedLifeYears { get; set; }
    public string? Notes { get; set; }
}

public class AssetUpdateDto : AssetCreateDto
{
    [Required]
    public string Status { get; set; } = Models.AssetStatus.Active;
}

public class CategoryDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class LocationDto
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string LocationType { get; set; } = string.Empty;
}
