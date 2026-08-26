using System.ComponentModel.DataAnnotations;

namespace RecreationFacilityPlatform.Api.DTOs;

public class WorkOrderReadDto
{
    public int WorkOrderId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetTag { get; set; } = string.Empty;
    public int? RelatedInspectionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }
}

public class WorkOrderCreateDto
{
    [Required]
    public int AssetId { get; set; }

    public int? RelatedInspectionId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public string Priority { get; set; } = Models.WorkOrderPriority.Medium;

    public string? AssignedTo { get; set; }
    public DateOnly? DueDate { get; set; }
    public decimal? EstimatedCost { get; set; }
}

public class WorkOrderUpdateDto : WorkOrderCreateDto
{
    [Required]
    public string Status { get; set; } = Models.WorkOrderStatus.Open;
    public decimal? ActualCost { get; set; }
}

public class WorkOrderStatusUpdateDto
{
    [Required]
    public string Status { get; set; } = Models.WorkOrderStatus.Open;
    public decimal? ActualCost { get; set; }
}
