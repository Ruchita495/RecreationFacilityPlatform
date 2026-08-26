using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InspectionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public InspectionsController(AppDbContext db) => _db = db;

    // GET /api/inspections?assetId=3&result=Fail
    [HttpGet]
    public async Task<ActionResult<List<InspectionReadDto>>> GetInspections(
        [FromQuery] int? assetId,
        [FromQuery] string? result)
    {
        var query = _db.Inspections
            .Include(i => i.Asset)
            .Include(i => i.ChecklistItems)
            .AsQueryable();

        if (assetId.HasValue) query = query.Where(i => i.AssetId == assetId.Value);
        if (!string.IsNullOrWhiteSpace(result)) query = query.Where(i => i.OverallResult == result);

        var inspections = await query
            .OrderByDescending(i => i.InspectionDate)
            .ToListAsync();

        return Ok(inspections.Select(MapToReadDto).ToList());
    }

    // GET /api/inspections/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<InspectionReadDto>> GetInspection(int id)
    {
        var inspection = await _db.Inspections
            .Include(i => i.Asset)
            .Include(i => i.ChecklistItems)
            .FirstOrDefaultAsync(i => i.InspectionId == id);

        if (inspection is null) return NotFound(new { message = $"Inspection {id} not found." });

        return Ok(MapToReadDto(inspection));
    }

    // POST /api/inspections
    // Creates the inspection, its checklist items, and - if requested and the
    // result is Fail/NeedsAttention - a linked WorkOrder, all in one call.
    [HttpPost]
    public async Task<ActionResult<InspectionReadDto>> CreateInspection(InspectionCreateDto dto)
    {
        if (!InspectionType.All.Contains(dto.InspectionType))
            return BadRequest(new { message = $"Invalid inspection type '{dto.InspectionType}'." });

        if (!InspectionResult.All.Contains(dto.OverallResult))
            return BadRequest(new { message = $"Invalid inspection result '{dto.OverallResult}'." });

        var asset = await _db.Assets.FindAsync(dto.AssetId);
        if (asset is null) return BadRequest(new { message = $"Asset {dto.AssetId} does not exist." });

        var inspection = new Inspection
        {
            AssetId = dto.AssetId,
            InspectorName = dto.InspectorName,
            InspectionType = dto.InspectionType,
            InspectionDate = dto.InspectionDate ?? DateTime.UtcNow,
            OverallResult = dto.OverallResult,
            Notes = dto.Notes,
            NextInspectionDue = dto.NextInspectionDue,
            CreatedAt = DateTime.UtcNow,
            ChecklistItems = dto.ChecklistItems.Select(c => new InspectionChecklistItem
            {
                ItemDescription = c.ItemDescription,
                Passed = c.Passed,
                Comments = c.Comments
            }).ToList()
        };

        _db.Inspections.Add(inspection);
        await _db.SaveChangesAsync();

        // Business rule: a failed / needs-attention inspection can automatically
        // raise a work order so nothing falls through the cracks.
        if (dto.CreateWorkOrderIfNeeded &&
            (dto.OverallResult == InspectionResult.Fail || dto.OverallResult == InspectionResult.NeedsAttention))
        {
            var workOrderNumber = await GenerateNextWorkOrderNumberAsync();

            var workOrder = new WorkOrder
            {
                WorkOrderNumber = workOrderNumber,
                AssetId = dto.AssetId,
                RelatedInspectionId = inspection.InspectionId,
                Title = $"Follow-up from {dto.InspectionType} inspection ({dto.OverallResult})",
                Description = dto.Notes ?? "Auto-generated from a failed/needs-attention inspection.",
                Priority = dto.OverallResult == InspectionResult.Fail ? WorkOrderPriority.High : WorkOrderPriority.Medium,
                Status = Models.WorkOrderStatus.Open,
                CreatedDate = DateTime.UtcNow
            };

            _db.WorkOrders.Add(workOrder);
            await _db.SaveChangesAsync();
        }

        await _db.Entry(inspection).Reference(i => i.Asset).LoadAsync();

        return CreatedAtAction(nameof(GetInspection), new { id = inspection.InspectionId }, MapToReadDto(inspection));
    }

    private async Task<string> GenerateNextWorkOrderNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"WO-{year}-";

        var countThisYear = await _db.WorkOrders.CountAsync(w => w.WorkOrderNumber.StartsWith(prefix));
        var nextSeq = countThisYear + 1;

        return $"{prefix}{nextSeq:D4}";
    }

    private static InspectionReadDto MapToReadDto(Inspection i) => new()
    {
        InspectionId = i.InspectionId,
        AssetId = i.AssetId,
        AssetName = i.Asset?.Name ?? string.Empty,
        AssetTag = i.Asset?.AssetTag ?? string.Empty,
        InspectorName = i.InspectorName,
        InspectionType = i.InspectionType,
        InspectionDate = i.InspectionDate,
        OverallResult = i.OverallResult,
        Notes = i.Notes,
        NextInspectionDue = i.NextInspectionDue,
        ChecklistItems = i.ChecklistItems.Select(c => new ChecklistItemDto
        {
            ChecklistItemId = c.ChecklistItemId,
            ItemDescription = c.ItemDescription,
            Passed = c.Passed,
            Comments = c.Comments
        }).ToList()
    };
}
