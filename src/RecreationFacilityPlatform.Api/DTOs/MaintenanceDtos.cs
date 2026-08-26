using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.DTOs;

public record MaintenanceScheduleDto(
    int Id,
    int AssetId,
    string AssetName,
    string TaskName,
    MaintenanceFrequency FrequencyType,
    DateTime? LastCompletedDate,
    DateTime NextDueDate,
    bool IsActive
);

public class CreateMaintenanceScheduleDto
{
    public int AssetId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MaintenanceFrequency FrequencyType { get; set; }
    public int? CustomIntervalDays { get; set; }
    public DateTime FirstDueDate { get; set; }
    public string? AssignedTeam { get; set; }
}

public record WorkOrderDto(
    int Id,
    int AssetId,
    string AssetName,
    string Title,
    WorkOrderStatus Status,
    WorkOrderPriority Priority,
    DateTime DueDate,
    DateTime? CompletedDate,
    string? AssignedTo,
    bool IsOverdue
);

public class CreateWorkOrderDto
{
    public int AssetId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
    public DateTime DueDate { get; set; }
    public string? AssignedTo { get; set; }
}

public class CompleteWorkOrderDto
{
    public string? CompletionNotes { get; set; }
}
