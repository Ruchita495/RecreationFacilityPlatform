using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;

namespace RecreationFacilityPlatform.Api.Controllers;

/// <summary>Read-only reference data used to populate dropdowns in the UI (categories, locations).</summary>
[ApiController]
[Route("api")]
public class LookupsController : ControllerBase
{
    private readonly AppDbContext _db;
    public LookupsController(AppDbContext db) => _db = db;

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() =>
        Ok(await _db.AssetCategories.Select(c => new { c.Id, c.Name, c.Description }).ToListAsync());

    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations() =>
        Ok(await _db.Locations.Select(l => new { l.Id, l.Name, l.Building, l.Floor, l.Zone }).ToListAsync());
}
