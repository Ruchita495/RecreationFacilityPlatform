-- =====================================================================
-- Recreation Facility Asset & Operations Management Platform
-- Raw SQL Server schema (reference copy of what EF Core Migrations will
-- generate). You do NOT need to run this by hand if you use
-- `dotnet ef database update` - see README.md. This file is here so you
-- can read the schema in one place, or create the DB manually if you'd
-- rather not use migrations.
-- =====================================================================

CREATE DATABASE RecreationFacilityDb;
GO
USE RecreationFacilityDb;
GO

-- ---------------------------------------------------------------
-- Lookup tables
-- ---------------------------------------------------------------
CREATE TABLE Locations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Building NVARCHAR(200) NULL,
    Floor NVARCHAR(50) NULL,
    Zone NVARCHAR(100) NULL,
    Description NVARCHAR(500) NULL
);

CREATE TABLE AssetCategories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL
);

-- ---------------------------------------------------------------
-- Assets (the hub table)
-- ---------------------------------------------------------------
CREATE TABLE Assets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssetTag NVARCHAR(50) NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL REFERENCES AssetCategories(Id),
    LocationId INT NOT NULL REFERENCES Locations(Id),
    Manufacturer NVARCHAR(150) NULL,
    Model NVARCHAR(150) NULL,
    SerialNumber NVARCHAR(150) NULL,
    PurchaseDate DATETIME2 NULL,
    PurchaseCost DECIMAL(12,2) NULL,
    InstallDate DATETIME2 NULL,
    WarrantyExpirationDate DATETIME2 NULL,
    ExpectedLifespanYears INT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',   -- Active | InRepair | Retired | Disposed
    Notes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE UNIQUE INDEX UX_Assets_AssetTag ON Assets(AssetTag);
CREATE INDEX IX_Assets_Status ON Assets(Status);
CREATE INDEX IX_Assets_Category_Location ON Assets(CategoryId, LocationId);

-- ---------------------------------------------------------------
-- Preventative maintenance: schedules (the plan) + work orders (the job)
-- ---------------------------------------------------------------
CREATE TABLE MaintenanceSchedules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssetId INT NOT NULL REFERENCES Assets(Id) ON DELETE CASCADE,
    TaskName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    FrequencyType NVARCHAR(20) NOT NULL,   -- Daily|Weekly|Monthly|Quarterly|SemiAnnually|Annually|Custom
    CustomIntervalDays INT NULL,
    LastCompletedDate DATETIME2 NULL,
    NextDueDate DATETIME2 NOT NULL,
    AssignedTeam NVARCHAR(150) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE INDEX IX_MaintenanceSchedules_NextDueDate ON MaintenanceSchedules(NextDueDate);
CREATE INDEX IX_MaintenanceSchedules_Asset_Active ON MaintenanceSchedules(AssetId, IsActive);

CREATE TABLE WorkOrders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssetId INT NOT NULL REFERENCES Assets(Id) ON DELETE CASCADE,
    MaintenanceScheduleId INT NULL REFERENCES MaintenanceSchedules(Id), -- ON DELETE NO ACTION (default) - see note in AppDbContext.cs
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Open',     -- Open|InProgress|Completed|Cancelled|Overdue
    Priority NVARCHAR(20) NOT NULL DEFAULT 'Medium',  -- Low|Medium|High|Critical
    DueDate DATETIME2 NOT NULL,
    CompletedDate DATETIME2 NULL,
    AssignedTo NVARCHAR(150) NULL,
    CompletionNotes NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_WorkOrders_Status_DueDate ON WorkOrders(Status, DueDate);
CREATE INDEX IX_WorkOrders_AssetId ON WorkOrders(AssetId);

-- ---------------------------------------------------------------
-- Inspections: reusable templates + actual completed inspections
-- ---------------------------------------------------------------
CREATE TABLE InspectionTemplates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    AssetCategoryId INT NOT NULL REFERENCES AssetCategories(Id)
);

CREATE TABLE InspectionTemplateItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InspectionTemplateId INT NOT NULL REFERENCES InspectionTemplates(Id) ON DELETE CASCADE,
    ItemDescription NVARCHAR(300) NOT NULL,
    SortOrder INT NOT NULL DEFAULT 0
);

CREATE TABLE Inspections (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssetId INT NOT NULL REFERENCES Assets(Id) ON DELETE CASCADE,
    InspectionTemplateId INT NOT NULL REFERENCES InspectionTemplates(Id),
    InspectorName NVARCHAR(150) NOT NULL,
    InspectionDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    OverallResult NVARCHAR(20) NOT NULL,    -- Pass|Fail|NeedsAttention
    Notes NVARCHAR(1000) NULL,
    NextInspectionDueDate DATETIME2 NULL
);

CREATE INDEX IX_Inspections_Asset_Date ON Inspections(AssetId, InspectionDate);

CREATE TABLE InspectionResultItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InspectionId INT NOT NULL REFERENCES Inspections(Id) ON DELETE CASCADE,
    InspectionTemplateItemId INT NOT NULL REFERENCES InspectionTemplateItems(Id),
    Result NVARCHAR(20) NOT NULL,   -- Pass|Fail|NotApplicable
    Comments NVARCHAR(500) NULL
);

-- ---------------------------------------------------------------
-- Seed data - enough to explore the API immediately
-- ---------------------------------------------------------------
INSERT INTO Locations (Name, Building, Floor) VALUES
    ('Main Pool - Pump Room', 'Aquatics Centre', 'B1'),
    ('Gymnasium A', 'Main Building', '1'),
    ('Outdoor Playground', 'Grounds', 'N/A');

INSERT INTO AssetCategories (Name, Description) VALUES
    ('Pool Equipment', 'Pumps, filters, chemical feeders'),
    ('Fitness Equipment', 'Cardio and strength machines'),
    ('Playground', 'Outdoor play structures');

INSERT INTO InspectionTemplates (Name, AssetCategoryId) VALUES
    ('Playground Safety Checklist', 3);

INSERT INTO InspectionTemplateItems (InspectionTemplateId, ItemDescription, SortOrder) VALUES
    (1, 'Guardrails secure and undamaged', 1),
    (1, 'No sharp edges or exposed bolts', 2),
    (1, 'Surfacing material at safe depth', 3);
