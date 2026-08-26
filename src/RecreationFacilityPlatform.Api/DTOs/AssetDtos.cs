using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.DTOs;

public record AssetDto(
    int Id,
    string AssetTag,
    string Name,
    string CategoryName,
    string LocationName,
    string? Manufacturer,
    string? Model,
    AssetStatus Status,
    DateTime? WarrantyExpirationDate,
    bool IsPastExpectedLifespan
);

public record AssetDetailDto(
    int Id,
    string AssetTag,
    string Name,
    int CategoryId,
    string CategoryName,
    int LocationId,
    string LocationName,
    string? Manufacturer,
    string? Model,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseCost,
    DateTime? InstallDate,
    DateTime? WarrantyExpirationDate,
    int? ExpectedLifespanYears,
    AssetStatus Status,
    string? Notes,
    int OpenWorkOrderCount,
    DateTime? LastInspectionDate
);

public class CreateAssetDto
{
    public string AssetTag { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int LocationId { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateTime? InstallDate { get; set; }
    public DateTime? WarrantyExpirationDate { get; set; }
    public int? ExpectedLifespanYears { get; set; }
}

public class UpdateAssetDto
{
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int LocationId { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? WarrantyExpirationDate { get; set; }
    public int? ExpectedLifespanYears { get; set; }
    public AssetStatus Status { get; set; }
    public string? Notes { get; set; }
}
