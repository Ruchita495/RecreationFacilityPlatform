using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Services;

public interface IInspectionService
{
    Task<List<InspectionTemplateDto>> GetTemplatesAsync(int? categoryId);
    Task<List<InspectionDto>> GetInspectionsAsync(int? assetId);
    Task<InspectionDto?> GetInspectionAsync(int id);
    Task<Inspection> SubmitInspectionAsync(SubmitInspectionDto dto);
}

public class InspectionService : IInspectionService
{
    private readonly AppDbContext _db;
    public InspectionService(AppDbContext db) => _db = db;

    public async Task<List<InspectionTemplateDto>> GetTemplatesAsync(int? categoryId)
    {
        var query = _db.InspectionTemplates.Include(t => t.Items).AsQueryable();
        if (categoryId.HasValue) query = query.Where(t => t.AssetCategoryId == categoryId);

        var templates = await query.ToListAsync();

        return templates.Select(t => new InspectionTemplateDto(
            t.Id, t.Name, t.AssetCategoryId,
            t.Items.OrderBy(i => i.SortOrder)
                .Select(i => new InspectionTemplateItemDto(i.Id, i.ItemDescription, i.SortOrder))
                .ToList()
        )).ToList();
    }

    public async Task<List<InspectionDto>> GetInspectionsAsync(int? assetId)
    {
        var query = _db.Inspections
            .Include(i => i.Asset)
            .Include(i => i.InspectionTemplate)
            .Include(i => i.ResultItems).ThenInclude(r => r.InspectionTemplateItem)
            .AsQueryable();

        if (assetId.HasValue) query = query.Where(i => i.AssetId == assetId);

        var inspections = await query.OrderByDescending(i => i.InspectionDate).ToListAsync();
        return inspections.Select(MapToDto).ToList();
    }

    public async Task<InspectionDto?> GetInspectionAsync(int id)
    {
        var inspection = await _db.Inspections
            .Include(i => i.Asset)
            .Include(i => i.InspectionTemplate)
            .Include(i => i.ResultItems).ThenInclude(r => r.InspectionTemplateItem)
            .FirstOrDefaultAsync(i => i.Id == id);

        return inspection is null ? null : MapToDto(inspection);
    }

    public async Task<Inspection> SubmitInspectionAsync(SubmitInspectionDto dto)
    {
        // Overall result is derived from the checklist, not trusted from client input -
        // one Fail anywhere means the asset fails inspection overall.
        var overallResult = dto.ResultItems.Any(r => r.Result == ChecklistItemResult.Fail)
            ? InspectionResult.Fail
            : dto.ResultItems.Any(r => r.Result == ChecklistItemResult.NotApplicable)
                ? InspectionResult.NeedsAttention
                : InspectionResult.Pass;

        var inspection = new Inspection
        {
            AssetId = dto.AssetId,
            InspectionTemplateId = dto.InspectionTemplateId,
            InspectorName = dto.InspectorName,
            InspectionDate = dto.InspectionDate ?? DateTime.UtcNow,
            OverallResult = overallResult,
            Notes = dto.Notes,
            NextInspectionDueDate = dto.NextInspectionDueDate,
            ResultItems = dto.ResultItems.Select(r => new InspectionResultItem
            {
                InspectionTemplateItemId = r.InspectionTemplateItemId,
                Result = r.Result,
                Comments = r.Comments
            }).ToList()
        };

        _db.Inspections.Add(inspection);
        await _db.SaveChangesAsync();

        // A failed safety item should generate real, trackable follow-up work -
        // not just sit in a report nobody reads.
        if (overallResult == InspectionResult.Fail)
        {
            _db.WorkOrders.Add(new WorkOrder
            {
                AssetId = dto.AssetId,
                Title = $"Follow-up repair from failed inspection #{inspection.Id}",
                Description = dto.Notes,
                Priority = WorkOrderPriority.High,
                DueDate = DateTime.UtcNow.Date.AddDays(2),
                Status = WorkOrderStatus.Open
            });
            await _db.SaveChangesAsync();
        }

        return inspection;
    }

    private static InspectionDto MapToDto(Inspection i) => new(
        i.Id, i.AssetId, i.Asset!.Name, i.InspectionTemplate!.Name,
        i.InspectorName, i.InspectionDate, i.OverallResult, i.Notes,
        i.ResultItems.Select(r => new InspectionResultItemDto(
            r.InspectionTemplateItemId, r.InspectionTemplateItem!.ItemDescription, r.Result, r.Comments)).ToList()
    );
}
