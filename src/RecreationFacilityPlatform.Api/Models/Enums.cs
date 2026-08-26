namespace RecreationFacilityPlatform.Api.Models;

public enum AssetStatus
{
    Active,
    InRepair,
    Retired,
    Disposed
}

public enum MaintenanceFrequency
{
    Daily,
    Weekly,
    Monthly,
    Quarterly,
    SemiAnnually,
    Annually,
    Custom
}

public enum WorkOrderStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled,
    Overdue
}

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum InspectionResult
{
    Pass,
    Fail,
    NeedsAttention
}

public enum ChecklistItemResult
{
    Pass,
    Fail,
    NotApplicable
}
