/* ==========================================================================
   Recreation Facility Asset & Operations Management Platform
   Database: SQL Server
   File: schema.sql
   Run this once against a new/empty database to create all tables.
   ========================================================================== */

IF DB_ID('RecreationFacilityDb') IS NULL
BEGIN
    CREATE DATABASE RecreationFacilityDb;
END
GO

USE RecreationFacilityDb;
GO

/* --------------------------------------------------------------------------
   1. Locations - physical facilities/areas (pool, gym, park, arena, etc.)
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Locations', 'U') IS NOT NULL DROP TABLE dbo.Locations;
CREATE TABLE dbo.Locations (
    LocationId      INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(150)   NOT NULL,
    Address         NVARCHAR(300)   NULL,
    LocationType    NVARCHAR(50)    NOT NULL,   -- e.g. Pool, Gym, Park, Arena, Community Centre
    CreatedAt       DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

/* --------------------------------------------------------------------------
   2. Asset Categories - classification for assets
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.AssetCategories', 'U') IS NOT NULL DROP TABLE dbo.AssetCategories;
CREATE TABLE dbo.AssetCategories (
    CategoryId      INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100)   NOT NULL,   -- e.g. HVAC, Pool Equipment, Fitness Equipment, Playground
    Description     NVARCHAR(300)   NULL
);
GO

/* --------------------------------------------------------------------------
   3. Assets - the core inventory table
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Assets', 'U') IS NOT NULL DROP TABLE dbo.Assets;
CREATE TABLE dbo.Assets (
    AssetId             INT IDENTITY(1,1) PRIMARY KEY,
    AssetTag            NVARCHAR(50)    NOT NULL UNIQUE,   -- human-readable code, e.g. HVAC-0007
    Name                NVARCHAR(150)   NOT NULL,
    CategoryId          INT             NOT NULL,
    LocationId          INT             NOT NULL,
    Manufacturer        NVARCHAR(150)   NULL,
    Model               NVARCHAR(150)   NULL,
    SerialNumber        NVARCHAR(150)   NULL,
    PurchaseDate        DATE            NULL,
    PurchaseCost        DECIMAL(12,2)   NULL,
    WarrantyExpiryDate  DATE            NULL,
    Status              NVARCHAR(20)    NOT NULL DEFAULT 'Active',  -- Active, InRepair, Retired, Disposed
    InstalledDate       DATE            NULL,
    ExpectedLifeYears   INT             NULL,
    Notes               NVARCHAR(1000)  NULL,
    CreatedAt           DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt           DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Assets_Category FOREIGN KEY (CategoryId) REFERENCES dbo.AssetCategories(CategoryId),
    CONSTRAINT FK_Assets_Location FOREIGN KEY (LocationId) REFERENCES dbo.Locations(LocationId),
    CONSTRAINT CK_Assets_Status CHECK (Status IN ('Active','InRepair','Retired','Disposed'))
);
GO

CREATE INDEX IX_Assets_CategoryId ON dbo.Assets(CategoryId);
CREATE INDEX IX_Assets_LocationId ON dbo.Assets(LocationId);
CREATE INDEX IX_Assets_Status ON dbo.Assets(Status);
GO

/* --------------------------------------------------------------------------
   4. Inspections - a completed inspection event for one asset
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Inspections', 'U') IS NOT NULL DROP TABLE dbo.Inspections;
CREATE TABLE dbo.Inspections (
    InspectionId        INT IDENTITY(1,1) PRIMARY KEY,
    AssetId              INT             NOT NULL,
    InspectorName        NVARCHAR(150)   NOT NULL,
    InspectionType       NVARCHAR(30)    NOT NULL DEFAULT 'Routine',  -- Routine, Safety, PostRepair
    InspectionDate       DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),
    OverallResult        NVARCHAR(20)    NOT NULL,  -- Pass, Fail, NeedsAttention
    Notes                NVARCHAR(1000)  NULL,
    NextInspectionDue     DATE            NULL,
    CreatedAt            DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Inspections_Asset FOREIGN KEY (AssetId) REFERENCES dbo.Assets(AssetId),
    CONSTRAINT CK_Inspections_Result CHECK (OverallResult IN ('Pass','Fail','NeedsAttention')),
    CONSTRAINT CK_Inspections_Type CHECK (InspectionType IN ('Routine','Safety','PostRepair'))
);
GO

CREATE INDEX IX_Inspections_AssetId ON dbo.Inspections(AssetId);
CREATE INDEX IX_Inspections_Date ON dbo.Inspections(InspectionDate);
GO

/* --------------------------------------------------------------------------
   5. Inspection Checklist Items - line items within one inspection
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.InspectionChecklistItems', 'U') IS NOT NULL DROP TABLE dbo.InspectionChecklistItems;
CREATE TABLE dbo.InspectionChecklistItems (
    ChecklistItemId  INT IDENTITY(1,1) PRIMARY KEY,
    InspectionId     INT             NOT NULL,
    ItemDescription  NVARCHAR(300)   NOT NULL,   -- e.g. "Check for visible corrosion"
    Passed           BIT             NOT NULL DEFAULT 1,
    Comments         NVARCHAR(500)   NULL,

    CONSTRAINT FK_ChecklistItems_Inspection FOREIGN KEY (InspectionId) REFERENCES dbo.Inspections(InspectionId) ON DELETE CASCADE
);
GO

CREATE INDEX IX_ChecklistItems_InspectionId ON dbo.InspectionChecklistItems(InspectionId);
GO

/* --------------------------------------------------------------------------
   6. Work Orders - tasks to repair/service/maintain an asset
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.WorkOrders', 'U') IS NOT NULL DROP TABLE dbo.WorkOrders;
CREATE TABLE dbo.WorkOrders (
    WorkOrderId       INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderNumber   NVARCHAR(30)    NOT NULL UNIQUE,   -- e.g. WO-2026-0001
    AssetId           INT             NOT NULL,
    RelatedInspectionId INT           NULL,             -- optional link back to the inspection that triggered this
    Title             NVARCHAR(200)   NOT NULL,
    Description       NVARCHAR(1000)  NULL,
    Priority          NVARCHAR(20)    NOT NULL DEFAULT 'Medium',  -- Low, Medium, High, Urgent
    Status            NVARCHAR(20)    NOT NULL DEFAULT 'Open',    -- Open, InProgress, OnHold, Completed, Cancelled
    AssignedTo        NVARCHAR(150)   NULL,
    CreatedDate       DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),
    DueDate           DATE            NULL,
    CompletedDate     DATETIME2       NULL,
    EstimatedCost     DECIMAL(12,2)   NULL,
    ActualCost        DECIMAL(12,2)   NULL,

    CONSTRAINT FK_WorkOrders_Asset FOREIGN KEY (AssetId) REFERENCES dbo.Assets(AssetId),
    CONSTRAINT FK_WorkOrders_Inspection FOREIGN KEY (RelatedInspectionId) REFERENCES dbo.Inspections(InspectionId),
    CONSTRAINT CK_WorkOrders_Priority CHECK (Priority IN ('Low','Medium','High','Urgent')),
    CONSTRAINT CK_WorkOrders_Status CHECK (Status IN ('Open','InProgress','OnHold','Completed','Cancelled'))
);
GO

CREATE INDEX IX_WorkOrders_AssetId ON dbo.WorkOrders(AssetId);
CREATE INDEX IX_WorkOrders_Status ON dbo.WorkOrders(Status);
GO

PRINT 'Schema created successfully.';
GO
