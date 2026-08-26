/* ==========================================================================
   Sample seed data - run AFTER schema.sql so you have something to look at
   ========================================================================== */
USE RecreationFacilityDb;
GO

INSERT INTO dbo.Locations (Name, Address, LocationType) VALUES
('Central Community Centre', '100 Main St, Windsor, ON', 'Community Centre'),
('Riverside Pool',           '250 River Rd, Windsor, ON', 'Pool'),
('Northside Arena',          '75 Rink Ave, Windsor, ON',  'Arena'),
('Greenfield Park',          '10 Park Way, Windsor, ON',  'Park');
GO

INSERT INTO dbo.AssetCategories (Name, Description) VALUES
('HVAC', 'Heating, ventilation and air conditioning equipment'),
('Pool Equipment', 'Pumps, filters, chemical dosing systems'),
('Fitness Equipment', 'Treadmills, weight machines, cardio equipment'),
('Playground Equipment', 'Outdoor play structures and surfacing'),
('Ice Equipment', 'Compressors, resurfacers, refrigeration systems');
GO

INSERT INTO dbo.Assets (AssetTag, Name, CategoryId, LocationId, Manufacturer, Model, SerialNumber, PurchaseDate, PurchaseCost, WarrantyExpiryDate, Status, InstalledDate, ExpectedLifeYears)
VALUES
('HVAC-0001', 'Rooftop AC Unit 1', 1, 1, 'Carrier', 'RTU-48', 'SN-88213', '2021-05-10', 18500.00, '2026-05-10', 'Active', '2021-06-01', 15),
('POOL-0002', 'Main Filtration Pump', 2, 2, 'Pentair', 'WhisperFlo', 'SN-55210', '2022-02-18', 4200.00, '2025-02-18', 'Active', '2022-03-01', 10),
('FIT-0003',  'Treadmill Row - Unit 3', 3, 1, 'Life Fitness', '95T', 'SN-33920', '2023-01-05', 6800.00, '2026-01-05', 'InRepair', '2023-01-20', 8),
('PLAY-0004', 'Climbing Structure', 4, 4, 'PlayCore', 'ClimbMax', 'SN-77410', '2020-06-15', 22000.00, NULL, 'Active', '2020-07-01', 20),
('ICE-0005',  'Ice Resurfacer', 5, 3, 'Zamboni', 'Model 552', 'SN-99012', '2019-09-01', 95000.00, '2024-09-01', 'Active', '2019-10-01', 12);
GO

INSERT INTO dbo.Inspections (AssetId, InspectorName, InspectionType, InspectionDate, OverallResult, Notes, NextInspectionDue)
VALUES
(3, 'Ruchita Patel', 'Safety', '2026-08-01', 'Fail', 'Belt slipping and unusual motor noise.', '2026-09-01'),
(1, 'Ruchita Patel', 'Routine', '2026-07-15', 'Pass', 'No issues found.', '2027-01-15'),
(2, 'Ruchita Patel', 'Routine', '2026-08-10', 'NeedsAttention', 'Minor leak at pump seal, monitor closely.', '2026-09-10');
GO

INSERT INTO dbo.InspectionChecklistItems (InspectionId, ItemDescription, Passed, Comments) VALUES
(1, 'Belt condition', 0, 'Visible wear and slipping'),
(1, 'Motor noise level', 0, 'Grinding noise on startup'),
(1, 'Emergency stop function', 1, NULL),
(2, 'Airflow and filter condition', 1, NULL),
(2, 'Thermostat calibration', 1, NULL),
(3, 'Pump seal integrity', 0, 'Small drip observed'),
(3, 'Pressure gauge reading', 1, NULL);
GO

INSERT INTO dbo.WorkOrders (WorkOrderNumber, AssetId, RelatedInspectionId, Title, Description, Priority, Status, AssignedTo, DueDate, EstimatedCost)
VALUES
('WO-2026-0001', 3, 1, 'Replace treadmill drive belt', 'Belt is worn and slipping, replace before next use.', 'High', 'InProgress', 'Sam Torres', '2026-08-28', 350.00),
('WO-2026-0002', 2, 3, 'Repair pump seal leak', 'Small leak found at seal during routine inspection.', 'Medium', 'Open', 'Priya Nair', '2026-09-05', 220.00);
GO

PRINT 'Seed data inserted successfully.';
GO
