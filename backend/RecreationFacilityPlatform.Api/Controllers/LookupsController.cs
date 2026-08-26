using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly AppDbContext _db;
    public LookupsController(AppDbContext db) => _db = db;

    // GET /api/lookups/categories
    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        var categories = await _db.AssetCategories
            .Select(c => new CategoryDto { CategoryId = c.CategoryId, Name = c.Name, Description = c.Description })
            .OrderBy(c => c.Name)
            .ToListAsync();

        return Ok(categories);
    }

    // GET /api/lookups/locations
    [HttpGet("locations")]
    public async Task<ActionResult<List<LocationDto>>> GetLocations()
    {
        var locations = await _db.Locations
            .Select(l => new LocationDto { LocationId = l.LocationId, Name = l.Name, Address = l.Address, LocationType = l.LocationType })
            .OrderBy(l => l.Name)
            .ToListAsync();

        return Ok(locations);
    }
}
