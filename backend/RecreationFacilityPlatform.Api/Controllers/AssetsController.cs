using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AssetsController(AppDbContext db) => _db = db;

    // GET /api/assets?status=Active&categoryId=2&locationId=1&search=pump
    [HttpGet]
    public async Task<ActionResult<List<AssetReadDto>>> GetAssets(
        [FromQuery] string? status,
        [FromQuery] int? categoryId,
        [FromQuery] int? locationId,
        [FromQuery] string? search)
    {
        var query = _db.Assets
            .Include(a => a.Category)
            .Include(a => a.Location)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status == status);

        if (categoryId.HasValue)
            query = query.Where(a => a.CategoryId == categoryId.Value);

        if (locationId.HasValue)
            query = query.Where(a => a.LocationId == locationId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a =>
                a.Name.Contains(search) ||
                a.AssetTag.Contains(search) ||
                (a.SerialNumber != null && a.SerialNumber.Contains(search)));

        var assets = await query
            .OrderBy(a => a.AssetTag)
            .Select(a => new AssetReadDto
            {
                AssetId = a.AssetId,
                AssetTag = a.AssetTag,
                Name = a.Name,
                CategoryId = a.CategoryId,
                CategoryName = a.Category!.Name,
                LocationId = a.LocationId,
                LocationName = a.Location!.Name,
                Manufacturer = a.Manufacturer,
                Model = a.Model,
                SerialNumber = a.SerialNumber,
                PurchaseDate = a.PurchaseDate,
                PurchaseCost = a.PurchaseCost,
                WarrantyExpiryDate = a.WarrantyExpiryDate,
                Status = a.Status,
                InstalledDate = a.InstalledDate,
                ExpectedLifeYears = a.ExpectedLifeYears,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                OpenWorkOrderCount = a.WorkOrders.Count(w => w.Status != Models.WorkOrderStatus.Completed && w.Status != Models.WorkOrderStatus.Cancelled),
                LastInspectionDate = a.Inspections
                    .OrderByDescending(i => i.InspectionDate)
                    .Select(i => (DateTime?)i.InspectionDate)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Ok(assets);
    }

    // GET /api/assets/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetReadDto>> GetAsset(int id)
    {
        var asset = await _db.Assets
            .Include(a => a.Category)
            .Include(a => a.Location)
            .Include(a => a.WorkOrders)
            .Include(a => a.Inspections)
            .FirstOrDefaultAsync(a => a.AssetId == id);

        if (asset is null) return NotFound(new { message = $"Asset {id} not found." });

        return Ok(MapToReadDto(asset));
    }

    // POST /api/assets
    [HttpPost]
    public async Task<ActionResult<AssetReadDto>> CreateAsset(AssetCreateDto dto)
    {
        var tagExists = await _db.Assets.AnyAsync(a => a.AssetTag == dto.AssetTag);
        if (tagExists)
            return Conflict(new { message = $"Asset tag '{dto.AssetTag}' is already in use." });

        var categoryExists = await _db.AssetCategories.AnyAsync(c => c.CategoryId == dto.CategoryId);
        var locationExists = await _db.Locations.AnyAsync(l => l.LocationId == dto.LocationId);
        if (!categoryExists || !locationExists)
            return BadRequest(new { message = "CategoryId or LocationId does not exist." });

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
            WarrantyExpiryDate = dto.WarrantyExpiryDate,
            InstalledDate = dto.InstalledDate,
            ExpectedLifeYears = dto.ExpectedLifeYears,
            Notes = dto.Notes,
            Status = AssetStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();

        await _db.Entry(asset).Reference(a => a.Category).LoadAsync();
        await _db.Entry(asset).Reference(a => a.Location).LoadAsync();

        return CreatedAtAction(nameof(GetAsset), new { id = asset.AssetId }, MapToReadDto(asset));
    }

    // PUT /api/assets/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AssetReadDto>> UpdateAsset(int id, AssetUpdateDto dto)
    {
        var asset = await _db.Assets
            .Include(a => a.Category)
            .Include(a => a.Location)
            .FirstOrDefaultAsync(a => a.AssetId == id);

        if (asset is null) return NotFound(new { message = $"Asset {id} not found." });

        var tagTaken = await _db.Assets.AnyAsync(a => a.AssetTag == dto.AssetTag && a.AssetId != id);
        if (tagTaken)
            return Conflict(new { message = $"Asset tag '{dto.AssetTag}' is already in use." });

        if (!AssetStatus.All.Contains(dto.Status))
            return BadRequest(new { message = $"Invalid status '{dto.Status}'." });

        asset.AssetTag = dto.AssetTag;
        asset.Name = dto.Name;
        asset.CategoryId = dto.CategoryId;
        asset.LocationId = dto.LocationId;
        asset.Manufacturer = dto.Manufacturer;
        asset.Model = dto.Model;
        asset.SerialNumber = dto.SerialNumber;
        asset.PurchaseDate = dto.PurchaseDate;
        asset.PurchaseCost = dto.PurchaseCost;
        asset.WarrantyExpiryDate = dto.WarrantyExpiryDate;
        asset.InstalledDate = dto.InstalledDate;
        asset.ExpectedLifeYears = dto.ExpectedLifeYears;
        asset.Notes = dto.Notes;
        asset.Status = dto.Status;
        asset.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        // reload navigation props in case Category/Location changed
        await _db.Entry(asset).Reference(a => a.Category).LoadAsync();
        await _db.Entry(asset).Reference(a => a.Location).LoadAsync();

        return Ok(MapToReadDto(asset));
    }

    // DELETE /api/assets/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var asset = await _db.Assets
            .Include(a => a.WorkOrders)
            .Include(a => a.Inspections)
            .FirstOrDefaultAsync(a => a.AssetId == id);

        if (asset is null) return NotFound(new { message = $"Asset {id} not found." });

        if (asset.WorkOrders.Any() || asset.Inspections.Any())
            return BadRequest(new
            {
                message = "This asset has inspection or work order history and cannot be deleted. " +
                           "Set its status to 'Retired' or 'Disposed' instead."
            });

        _db.Assets.Remove(asset);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static AssetReadDto MapToReadDto(Asset a) => new()
    {
        AssetId = a.AssetId,
        AssetTag = a.AssetTag,
        Name = a.Name,
        CategoryId = a.CategoryId,
        CategoryName = a.Category?.Name ?? string.Empty,
        LocationId = a.LocationId,
        LocationName = a.Location?.Name ?? string.Empty,
        Manufacturer = a.Manufacturer,
        Model = a.Model,
        SerialNumber = a.SerialNumber,
        PurchaseDate = a.PurchaseDate,
        PurchaseCost = a.PurchaseCost,
        WarrantyExpiryDate = a.WarrantyExpiryDate,
        Status = a.Status,
        InstalledDate = a.InstalledDate,
        ExpectedLifeYears = a.ExpectedLifeYears,
        Notes = a.Notes,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt,
        OpenWorkOrderCount = a.WorkOrders?.Count(w => w.Status != Models.WorkOrderStatus.Completed && w.Status != Models.WorkOrderStatus.Cancelled) ?? 0,
        LastInspectionDate = a.Inspections != null && a.Inspections.Any()
            ? a.Inspections.OrderByDescending(i => i.InspectionDate).First().InspectionDate
            : null
    };
}
