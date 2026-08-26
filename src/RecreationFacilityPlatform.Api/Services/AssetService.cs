using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Services;

public interface IAssetService
{
    Task<List<AssetDto>> GetAssetsAsync(int? categoryId, int? locationId, AssetStatus? status);
    Task<AssetDetailDto?> GetAssetDetailAsync(int id);
    Task<Asset> CreateAssetAsync(CreateAssetDto dto);
    Task<bool> UpdateAssetAsync(int id, UpdateAssetDto dto);
    Task<bool> RetireAssetAsync(int id);
}

public class AssetService : IAssetService
{
    private readonly AppDbContext _db;
    public AssetService(AppDbContext db) => _db = db;

    public async Task<List<AssetDto>> GetAssetsAsync(int? categoryId, int? locationId, AssetStatus? status)
    {
        var query = _db.Assets
            .Include(a => a.Category)
            .Include(a => a.Location)
            .AsQueryable();

        if (categoryId.HasValue) query = query.Where(a => a.CategoryId == categoryId);
        if (locationId.HasValue) query = query.Where(a => a.LocationId == locationId);
        if (status.HasValue) query = query.Where(a => a.Status == status);

        return await query
            .OrderBy(a => a.AssetTag)
            .Select(a => new AssetDto(
                a.Id, a.AssetTag, a.Name,
                a.Category!.Name, a.Location!.Name,
                a.Manufacturer, a.Model, a.Status,
                a.WarrantyExpirationDate,
                a.ExpectedLifespanYears != null && a.InstallDate != null &&
                    a.InstallDate.Value.AddYears(a.ExpectedLifespanYears.Value) < DateTime.UtcNow))
            .ToListAsync();
    }

    public async Task<AssetDetailDto?> GetAssetDetailAsync(int id)
    {
        var asset = await _db.Assets
            .Include(a => a.Category)
            .Include(a => a.Location)
            .Include(a => a.WorkOrders)
            .Include(a => a.Inspections)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asset is null) return null;

        return new AssetDetailDto(
            asset.Id, asset.AssetTag, asset.Name,
            asset.CategoryId, asset.Category!.Name,
            asset.LocationId, asset.Location!.Name,
            asset.Manufacturer, asset.Model, asset.SerialNumber,
            asset.PurchaseDate, asset.PurchaseCost, asset.InstallDate,
            asset.WarrantyExpirationDate, asset.ExpectedLifespanYears,
            asset.Status, asset.Notes,
            asset.WorkOrders.Count(w => w.Status == WorkOrderStatus.Open || w.Status == WorkOrderStatus.InProgress),
            asset.Inspections.OrderByDescending(i => i.InspectionDate).FirstOrDefault()?.InspectionDate
        );
    }

    public async Task<Asset> CreateAssetAsync(CreateAssetDto dto)
    {
        var exists = await _db.Assets.AnyAsync(a => a.AssetTag == dto.AssetTag);
        if (exists) throw new InvalidOperationException($"Asset tag '{dto.AssetTag}' is already in use.");

        var asset = new Asset
        {
            AssetTag = dto.AssetTag,
            Name = dto.Name,
            CategoryId = dto.CategoryId,
            LocationId = dto.LocationId,
            Manufacturer = dto.Manufacturer,
            Model = dto.Model,
            SerialNumber = dto.SerialNumber,
            PurchaseDate = dto.PurchaseDate,
            PurchaseCost = dto.PurchaseCost,
            InstallDate = dto.InstallDate,
            WarrantyExpirationDate = dto.WarrantyExpirationDate,
            ExpectedLifespanYears = dto.ExpectedLifespanYears,
            Status = AssetStatus.Active
        };

        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();
        return asset;
    }

    public async Task<bool> UpdateAssetAsync(int id, UpdateAssetDto dto)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset is null) return false;

        asset.Name = dto.Name;
        asset.CategoryId = dto.CategoryId;
        asset.LocationId = dto.LocationId;
        asset.Manufacturer = dto.Manufacturer;
        asset.Model = dto.Model;
        asset.SerialNumber = dto.SerialNumber;
        asset.WarrantyExpirationDate = dto.WarrantyExpirationDate;
        asset.ExpectedLifespanYears = dto.ExpectedLifespanYears;
        asset.Status = dto.Status;
        asset.Notes = dto.Notes;
        asset.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    // We never hard-delete an asset - it has maintenance and inspection history that
    // must be kept for compliance/audit reasons. "Retiring" it is a soft delete.
    public async Task<bool> RetireAssetAsync(int id)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset is null) return false;

        asset.Status = AssetStatus.Retired;
        asset.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }
}
