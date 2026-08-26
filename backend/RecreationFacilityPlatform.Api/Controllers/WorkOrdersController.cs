using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkOrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public WorkOrdersController(AppDbContext db) => _db = db;

    // GET /api/workorders?status=Open&priority=High&assetId=3
    [HttpGet]
    public async Task<ActionResult<List<WorkOrderReadDto>>> GetWorkOrders(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] int? assetId)
    {
        var query = _db.WorkOrders.Include(w => w.Asset).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(w => w.Status == status);
        if (!string.IsNullOrWhiteSpace(priority)) query = query.Where(w => w.Priority == priority);
        if (assetId.HasValue) query = query.Where(w => w.AssetId == assetId.Value);

        var workOrders = await query
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();

        return Ok(workOrders.Select(MapToReadDto).ToList());
    }

    // GET /api/workorders/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderReadDto>> GetWorkOrder(int id)
    {
        var wo = await _db.WorkOrders.Include(w => w.Asset).FirstOrDefaultAsync(w => w.WorkOrderId == id);
        if (wo is null) return NotFound(new { message = $"Work order {id} not found." });
        return Ok(MapToReadDto(wo));
    }

    // POST /api/workorders
    [HttpPost]
    public async Task<ActionResult<WorkOrderReadDto>> CreateWorkOrder(WorkOrderCreateDto dto)
    {
        if (!WorkOrderPriority.All.Contains(dto.Priority))
            return BadRequest(new { message = $"Invalid priority '{dto.Priority}'." });

        var asset = await _db.Assets.FindAsync(dto.AssetId);
        if (asset is null) return BadRequest(new { message = $"Asset {dto.AssetId} does not exist." });

        if (dto.RelatedInspectionId.HasValue)
        {
            var inspectionExists = await _db.Inspections.AnyAsync(i => i.InspectionId == dto.RelatedInspectionId.Value);
            if (!inspectionExists)
                return BadRequest(new { message = $"Inspection {dto.RelatedInspectionId} does not exist." });
        }

        var workOrderNumber = await GenerateNextWorkOrderNumberAsync();

        var wo = new WorkOrder
        {
            WorkOrderNumber = workOrderNumber,
            AssetId = dto.AssetId,
            RelatedInspectionId = dto.RelatedInspectionId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = Models.WorkOrderStatus.Open,
            AssignedTo = dto.AssignedTo,
            DueDate = dto.DueDate,
            EstimatedCost = dto.EstimatedCost,
            CreatedDate = DateTime.UtcNow
        };

        _db.WorkOrders.Add(wo);
        await _db.SaveChangesAsync();
        await _db.Entry(wo).Reference(w => w.Asset).LoadAsync();

        return CreatedAtAction(nameof(GetWorkOrder), new { id = wo.WorkOrderId }, MapToReadDto(wo));
    }

    // PUT /api/workorders/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkOrderReadDto>> UpdateWorkOrder(int id, WorkOrderUpdateDto dto)
    {
        var wo = await _db.WorkOrders.Include(w => w.Asset).FirstOrDefaultAsync(w => w.WorkOrderId == id);
        if (wo is null) return NotFound(new { message = $"Work order {id} not found." });

        if (!WorkOrderPriority.All.Contains(dto.Priority))
            return BadRequest(new { message = $"Invalid priority '{dto.Priority}'." });
        if (!Models.WorkOrderStatus.All.Contains(dto.Status))
            return BadRequest(new { message = $"Invalid status '{dto.Status}'." });

        wo.Title = dto.Title;
        wo.Description = dto.Description;
        wo.Priority = dto.Priority;
        wo.AssignedTo = dto.AssignedTo;
        wo.DueDate = dto.DueDate;
        wo.EstimatedCost = dto.EstimatedCost;
        wo.ActualCost = dto.ActualCost;

        ApplyStatusChange(wo, dto.Status);

        await _db.SaveChangesAsync();
        return Ok(MapToReadDto(wo));
    }

    // PATCH /api/workorders/5/status  { "status": "Completed", "actualCost": 199.99 }
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<WorkOrderReadDto>> UpdateStatus(int id, WorkOrderStatusUpdateDto dto)
    {
        var wo = await _db.WorkOrders.Include(w => w.Asset).FirstOrDefaultAsync(w => w.WorkOrderId == id);
        if (wo is null) return NotFound(new { message = $"Work order {id} not found." });

        if (!Models.WorkOrderStatus.All.Contains(dto.Status))
            return BadRequest(new { message = $"Invalid status '{dto.Status}'." });

        ApplyStatusChange(wo, dto.Status);
        if (dto.ActualCost.HasValue) wo.ActualCost = dto.ActualCost;

        await _db.SaveChangesAsync();
        return Ok(MapToReadDto(wo));
    }

    // DELETE /api/workorders/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWorkOrder(int id)
    {
        var wo = await _db.WorkOrders.FindAsync(id);
        if (wo is null) return NotFound(new { message = $"Work order {id} not found." });

        _db.WorkOrders.Remove(wo);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static void ApplyStatusChange(WorkOrder wo, string newStatus)
    {
        wo.Status = newStatus;
        if (newStatus == Models.WorkOrderStatus.Completed && wo.CompletedDate is null)
            wo.CompletedDate = DateTime.UtcNow;
        else if (newStatus != Models.WorkOrderStatus.Completed)
            wo.CompletedDate = null;
    }

    private async Task<string> GenerateNextWorkOrderNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"WO-{year}-";
        var countThisYear = await _db.WorkOrders.CountAsync(w => w.WorkOrderNumber.StartsWith(prefix));
        return $"{prefix}{(countThisYear + 1):D4}";
    }

    private static WorkOrderReadDto MapToReadDto(WorkOrder w) => new()
    {
        WorkOrderId = w.WorkOrderId,
        WorkOrderNumber = w.WorkOrderNumber,
        AssetId = w.AssetId,
        AssetName = w.Asset?.Name ?? string.Empty,
        AssetTag = w.Asset?.AssetTag ?? string.Empty,
        RelatedInspectionId = w.RelatedInspectionId,
        Title = w.Title,
        Description = w.Description,
        Priority = w.Priority,
        Status = w.Status,
        AssignedTo = w.AssignedTo,
        CreatedDate = w.CreatedDate,
        DueDate = w.DueDate,
        CompletedDate = w.CompletedDate,
        EstimatedCost = w.EstimatedCost,
        ActualCost = w.ActualCost
    };
}
