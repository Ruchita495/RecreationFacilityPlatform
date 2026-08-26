using Microsoft.AspNetCore.Mvc;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;
using RecreationFacilityPlatform.Api.Services;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _assetService;
    public AssetsController(IAssetService assetService) => _assetService = assetService;

    /// <summary>List assets, optionally filtered by category, location, or status.</summary>
    [HttpGet]
    public async Task<ActionResult<List<AssetDto>>> GetAssets(
        [FromQuery] int? categoryId, [FromQuery] int? locationId, [FromQuery] AssetStatus? status)
    {
        return Ok(await _assetService.GetAssetsAsync(categoryId, locationId, status));
    }

    /// <summary>Full detail for one asset, including open work order count and last inspection date.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetDetailDto>> GetAsset(int id)
    {
        var asset = await _assetService.GetAssetDetailAsync(id);
        return asset is null ? NotFound() : Ok(asset);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsset(CreateAssetDto dto)
    {
        try
        {
            var asset = await _assetService.CreateAssetAsync(dto);
            return CreatedAtAction(nameof(GetAsset), new { id = asset.Id }, asset);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateAsset(int id, UpdateAssetDto dto)
    {
        var updated = await _assetService.UpdateAssetAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-delete: marks the asset Retired instead of removing its history.</summary>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> RetireAsset(int id)
    {
        var retired = await _assetService.RetireAssetAsync(id);
        return retired ? NoContent() : NotFound();
    }
}
