namespace RecreationFacilityPlatform.Api.Models;

// Stored as strings in the database (see AppDbContext), so these are for
// readability and validation in C# code - not raw ints in SQL.

public static class AssetStatus
{
    public const string Active = "Active";
    public const string InRepair = "InRepair";
    public const string Retired = "Retired";
    public const string Disposed = "Disposed";

    public static readonly string[] All = { Active, InRepair, Retired, Disposed };
}

public static class InspectionType
{
    public const string Routine = "Routine";
    public const string Safety = "Safety";
    public const string PostRepair = "PostRepair";

    public static readonly string[] All = { Routine, Safety, PostRepair };
}

public static class InspectionResult
{
    public const string Pass = "Pass";
    public const string Fail = "Fail";
    public const string NeedsAttention = "NeedsAttention";

    public static readonly string[] All = { Pass, Fail, NeedsAttention };
}

public static class WorkOrderPriority
{
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
    public const string Urgent = "Urgent";

    public static readonly string[] All = { Low, Medium, High, Urgent };
}

public static class WorkOrderStatus
{
    public const string Open = "Open";
    public const string InProgress = "InProgress";
    public const string OnHold = "OnHold";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { Open, InProgress, OnHold, Completed, Cancelled };
}
