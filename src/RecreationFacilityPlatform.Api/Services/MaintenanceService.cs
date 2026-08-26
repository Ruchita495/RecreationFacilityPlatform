using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Data;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Services;

public interface IMaintenanceService
{
    Task<List<MaintenanceScheduleDto>> GetSchedulesAsync(int? assetId);
    Task<MaintenanceSchedule> CreateScheduleAsync(CreateMaintenanceScheduleDto dto);

    Task<List<WorkOrderDto>> GetWorkOrdersAsync(WorkOrderStatus? status, bool overdueOnly);
    Task<WorkOrder> CreateWorkOrderAsync(CreateWorkOrderDto dto);
    Task<bool> CompleteWorkOrderAsync(int id, CompleteWorkOrderDto dto);

    /// <summary>
    /// The heart of "preventative" maintenance: scans every active schedule and, for
    /// any whose NextDueDate has arrived, opens a WorkOrder and rolls the schedule's
    /// due date forward. Safe to call repeatedly - it never double-books a schedule
    /// that already has an open work order pending.
    /// </summary>
    Task<int> GenerateDueWorkOrdersAsync();
}

public class MaintenanceService : IMaintenanceService
{
    private readonly AppDbContext _db;
    public MaintenanceService(AppDbContext db) => _db = db;

    public async Task<List<MaintenanceScheduleDto>> GetSchedulesAsync(int? assetId)
    {
        var query = _db.MaintenanceSchedules.Include(m => m.Asset).AsQueryable();
        if (assetId.HasValue) query = query.Where(m => m.AssetId == assetId);

        return await query
            .OrderBy(m => m.NextDueDate)
            .Select(m => new MaintenanceScheduleDto(
                m.Id, m.AssetId, m.Asset!.Name, m.TaskName, m.FrequencyType,
                m.LastCompletedDate, m.NextDueDate, m.IsActive))
            .ToListAsync();
    }

    public async Task<MaintenanceSchedule> CreateScheduleAsync(CreateMaintenanceScheduleDto dto)
    {
        var schedule = new MaintenanceSchedule
        {
            AssetId = dto.AssetId,
            TaskName = dto.TaskName,
            Description = dto.Description,
            FrequencyType = dto.FrequencyType,
            CustomIntervalDays = dto.CustomIntervalDays,
            NextDueDate = dto.FirstDueDate,
            AssignedTeam = dto.AssignedTeam,
            IsActive = true
        };

        _db.MaintenanceSchedules.Add(schedule);
        await _db.SaveChangesAsync();
        return schedule;
    }

    public async Task<List<WorkOrderDto>> GetWorkOrdersAsync(WorkOrderStatus? status, bool overdueOnly)
    {
        var query = _db.WorkOrders.Include(w => w.Asset).AsQueryable();

        if (status.HasValue) query = query.Where(w => w.Status == status);
        if (overdueOnly)
            query = query.Where(w =>
                w.DueDate < DateTime.UtcNow &&
                w.Status != WorkOrderStatus.Completed &&
                w.Status != WorkOrderStatus.Cancelled);

        return await query
            .OrderBy(w => w.DueDate)
            .Select(w => new WorkOrderDto(
                w.Id, w.AssetId, w.Asset!.Name, w.Title, w.Status, w.Priority,
                w.DueDate, w.CompletedDate, w.AssignedTo,
                w.DueDate < DateTime.UtcNow && w.Status != WorkOrderStatus.Completed && w.Status != WorkOrderStatus.Cancelled))
            .ToListAsync();
    }

    public async Task<WorkOrder> CreateWorkOrderAsync(CreateWorkOrderDto dto)
    {
        var workOrder = new WorkOrder
        {
            AssetId = dto.AssetId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            AssignedTo = dto.AssignedTo,
            Status = WorkOrderStatus.Open
        };

        _db.WorkOrders.Add(workOrder);
        await _db.SaveChangesAsync();
        return workOrder;
    }

    public async Task<bool> CompleteWorkOrderAsync(int id, CompleteWorkOrderDto dto)
    {
        var workOrder = await _db.WorkOrders.FindAsync(id);
        if (workOrder is null) return false;

        workOrder.Status = WorkOrderStatus.Completed;
        workOrder.CompletedDate = DateTime.UtcNow;
        workOrder.CompletionNotes = dto.CompletionNotes;

        // If this work order came from a recurring schedule, roll the schedule forward
        // so the next occurrence gets generated automatically when it comes due.
        if (workOrder.MaintenanceScheduleId.HasValue)
        {
            var schedule = await _db.MaintenanceSchedules.FindAsync(workOrder.MaintenanceScheduleId.Value);
            if (schedule is not null)
            {
                schedule.LastCompletedDate = DateTime.UtcNow;
                schedule.NextDueDate = DateTime.UtcNow.Date.AddDays(schedule.IntervalInDays());
            }
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<int> GenerateDueWorkOrdersAsync()
    {
        var today = DateTime.UtcNow.Date;

        var dueSchedules = await _db.MaintenanceSchedules
            .Where(s => s.IsActive && s.NextDueDate <= today)
            .ToListAsync();

        int created = 0;
        foreach (var schedule in dueSchedules)
        {
            // Don't create a duplicate if an open work order already exists for this schedule.
            var alreadyOpen = await _db.WorkOrders.AnyAsync(w =>
                w.MaintenanceScheduleId == schedule.Id &&
                (w.Status == WorkOrderStatus.Open || w.Status == WorkOrderStatus.InProgress));

            if (alreadyOpen) continue;

            _db.WorkOrders.Add(new WorkOrder
            {
                AssetId = schedule.AssetId,
                MaintenanceScheduleId = schedule.Id,
                Title = schedule.TaskName,
                Description = schedule.Description,
                Priority = WorkOrderPriority.Medium,
                DueDate = schedule.NextDueDate,
                Status = WorkOrderStatus.Open
            });
            created++;
        }

        if (created > 0) await _db.SaveChangesAsync();
        return created;
    }
}
