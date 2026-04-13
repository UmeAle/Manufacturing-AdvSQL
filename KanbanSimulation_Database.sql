/*
* FILE          : AssemblyFactoryDatabase.sql
* PROJECT       : PROJECT – MANUFACTURING SCENARIO
* PROGRAMMER    : Eumee Garcia and Jeff Tieng
* FIRST VERSION : 2026-03-24
* DESCRIPTION   : This script creates and initializes the AssemblyFactoryDatabase used to simulate
*				  a lamp assembly production environment.
*
* The script performs the following tasks:
*   - Creates the AssemblyFactoryDatabase if it does not already exist
*   - Defines all core tables required for the simulation:
*         Employee
*         Part
*         Workstation
*         Bin
*         RestockRequest
*         LampAssembly
*         Configuration
*
*   - Establishes primary keys, foreign keys, constraints, and indexes
*     to maintain data integrity and optimize performance.
*
*   - Inserts configuration values and test data for simulation purposes,
*     including employees, workstations, parts, and bin capacities.
*
*   - Creates stored procedures to support core operations:
*         creating restock requests
*         finishing restock requests
*         refilling bins
*         consuming parts during assembly
*         inserting completed lamp records
*
*   - Implements a view (vw_LowBins) to identify bins that require restocking.
*
*   - Includes a trigger (tr_CreateRestockRequestWhenBinLow) that automatically
*     generates restock requests when bin quantities fall below the defined threshold.
*
*   - Provides a function (fn_GetRefillAmount) to calculate the refill quantity
*     based on the starting bin capacity of each part.
*
* This database supports the simulation logic for tracking part usage,
* employee activity, workstation assignments, and restocking workflows
* in the lamp assembly process.
*/


-- CREATE DATABASE
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name='AssemblyFactoryDatabase')
BEGIN
CREATE DATABASE [AssemblyFactoryDatabase];
END

GO
USE [AssemblyFactoryDatabase];

-- EMPLOYEE TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employee')
BEGIN
	CREATE TABLE [Employee] (
		EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
		[FirstName] VARCHAR(100) NOT NULL,
		[LastName] VARCHAR(100) NOT NULL,
		Role VARCHAR(20) NOT NULL CHECK (Role IN ('runner','assembler')),
		ExperienceLevel VARCHAR(20) NOT NULL CHECK (ExperienceLevel IN ('new','experienced','super'))
	)

	CREATE INDEX idx_firstname_lastname ON Employee(Firstname, LastName)
END

-- PART TABLE
GO 
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Part')
BEGIN
	CREATE TABLE [Part] (
		PartID INT PRIMARY KEY,
		[Name] VARCHAR(100) NOT NULL,
		[Description] VARCHAR(255),
		StartingBinCapacity INT NOT NULL
	)

	CREATE UNIQUE INDEX idx_partname ON Part(Name)
END

-- WORKSTATION TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Workstation')
BEGIN
	CREATE TABLE [Workstation] (
		WorkstationID INT IDENTITY(1,1) PRIMARY KEY,
		StationCode VARCHAR(10) NOT NULL UNIQUE,
		AssignedEmployeeID INT,

		CONSTRAINT fk_workstation_employee FOREIGN KEY (AssignedEmployeeID) REFERENCES Employee(EmployeeID)
	)
END

-- BIN TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bin')
BEGIN
	CREATE TABLE [Bin] (
		BinID INT IDENTITY(1,1) PRIMARY KEY,
		WorkstationID INT NOT NULL,
		PartID INT NOT NULL,
		CurrentCount INT NOT NULL,
		MaxCapacity INT NOT NULL,
		LowThreshold INT NOT NULL,
		LastRestock DATETIME,

		CONSTRAINT fk_bin_workstation FOREIGN KEY (WorkstationID) REFERENCES Workstation(WorkstationID),
		CONSTRAINT fk_bin_part FOREIGN KEY (PartID) REFERENCES Part(PartID)
	)

	CREATE INDEX idx_binpart ON Bin(PartID)
	CREATE UNIQUE INDEX idx_partperworkstation ON Bin(WorkstationID, PartID)
END

-- RESTOCK REQUEST TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RestockRequest')
BEGIN
	CREATE TABLE [RestockRequest] (
		RequestID INT IDENTITY(1,1) PRIMARY KEY,
		RunnerID INT,
		BinID INT NOT NULL,
		Status VARCHAR(10) NOT NULL CHECK (Status IN ('processing', 'completed')),
		InitialAmount INT,
		RefillAmount INT,
		NewAmount INT,
		RefilledAt DATETIME,
		RequestedAt DATETIME NOT NULL,
		CompletedAt DATETIME,
		
		CONSTRAINT fk_refill_runner FOREIGN KEY (RunnerID) REFERENCES Employee(EmployeeID),
		CONSTRAINT fk_refill_bin FOREIGN KEY (BinID) REFERENCES Bin(BinID)
	)

	CREATE INDEX idx_restockbin ON RestockRequest(BinID)
	CREATE INDEX idx_restockrunner ON RestockRequest(RunnerID)
	CREATE INDEX idx_restockstatus ON RestockRequest(Status)
END

-- LAMP ASSEMBLY TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LampAssembly')
BEGIN
	CREATE TABLE [LampAssembly] (
		LampID INT IDENTITY(1,1) PRIMARY KEY,
		Status VARCHAR(20) NOT NULL CHECK (Status IN ('in_progress','completed_pass', 'completed_fail')),
		AssemblingEmployeeID INT NOT NULL,
		WorkstationID INT NOT NULL,
		AssemblyDurationInSeconds INT,
		AssemblyStartedAt DATETIME,
		AssemblyCompletedAt DATETIME,

		CONSTRAINT fk_assembly_employee FOREIGN KEY (AssemblingEmployeeID) REFERENCES Employee(EmployeeID),
		CONSTRAINT fk_assembly_workstation FOREIGN KEY (WorkstationID) REFERENCES Workstation(WorkstationID)
	)

	CREATE INDEX idx_lamp_workstation ON LampAssembly(WorkstationID)
	CREATE INDEX idx_lamp_employee ON LampAssembly(AssemblingEmployeeID)
	CREATE INDEX idx_lamp_status ON LampAssembly(Status)
END

-- CONFIGURATION TABLE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Configuration')
BEGIN
	CREATE TABLE [Configuration] (
		ConfigurationKey VARCHAR(100) PRIMARY KEY,
		ConfigurationValue VARCHAR(100) NOT NULL,
		Description Varchar(255)
	)
END
GO

-- TEST CONFIGURATION SETTINGS WITH DESCRIPTION
INSERT INTO Configuration (ConfigurationKey, ConfigurationValue, Description) VALUES
('TimeScale', '30', 'How many seconds pass per simulated seconds'),
('OrderQuantity', '100', 'Total lamps to produce'),
('LowBinThreshold', '5', 'Notify runner when bin reaches this amount'),
('RunnerRefillIntervalMinutes', '5', 'Runner refill cycle in simulated minutes'),
('ExperiencedAssemblySeconds', '60', 'Base assembly time for experienced worker'),
('NewWorkerTimeMultiplier', '1.5', 'New worker takes 50 percent longer'),
('AssemblyVariancePercent', '10', 'Assembly time variance percent'),
('SuperWorkerTimeMultiplier', '0.85', 'Super worker takes 15 percent less time'),
('NewDefectRate', '0.0085', 'Defect rate for new worker'),
('ExperiencedDefectRate', '0.005', 'Defect rate for experienced worker'),
('SuperDefectRate', '0.0015', 'Defect rate for super worker');

-- TEST DATA FOR MILESTONE 2 SIMULATION

-- EMPLOYEE
INSERT INTO Employee ([FirstName], [LastName], Role, ExperienceLevel) VALUES  
('John','Smith','assembler','experienced'),
('Jane','Doe','assembler','new'),
('William','Bollard','assembler','super'),
('Bruce','Wayne','runner','experienced');

-- WORKSTATION
INSERT INTO Workstation (StationCode, AssignedEmployeeID) VALUES  
('WS1',1),
('WS2',2),
('WS3',3);

-- PARTS
INSERT INTO Part VALUES  
(1, 'Harness','Wiring harness',55),  
(2, 'Reflector','Reflector',35),  
(3, 'Housing','Housing',24),  
(4, 'Lens','Lens',40),  
(5, 'Bulb','Bulb',60),  
(6, 'Bezel','Bezel',75);

-- BINS FOR ALL WORKSTATIONS
INSERT INTO Bin (WorkstationID, PartID, CurrentCount, MaxCapacity, LowThreshold, LastRestock) VALUES  
-- WS1
(1,1,55,55,5,NULL),
(1,2,35,35,5,NULL),
(1,3,24,24,5,NULL),
(1,4,40,40,5,NULL),
(1,5,60,60,5,NULL),
(1,6,75,75,5,NULL),

-- WS2
(2,1,55,55,5,NULL),
(2,2,35,35,5,NULL),
(2,3,24,24,5,NULL),
(2,4,40,40,5,NULL),
(2,5,60,60,5,NULL),
(2,6,75,75,5,NULL),

-- WS3
(3,1,55,55,5,NULL),
(3,2,35,35,5,NULL),
(3,3,24,24,5,NULL),
(3,4,40,40,5,NULL),
(3,5,60,60,5,NULL),
(3,6,75,75,5,NULL);

-- CHECK IF DATA EXISTS
SELECT 
	b.BinID,
    b.WorkstationID,
    p.Name AS PartName,
    b.CurrentCount,
    b.MaxCapacity,
    b.LowThreshold
FROM Bin b
INNER JOIN Part p ON b.PartID = p.PartID
ORDER BY b.WorkstationID, b.PartID;
GO

-- STORED PROCEDURES

CREATE OR ALTER PROCEDURE sp_CreateNewRestockRequest
	@RunnerID INT,
	@BinID INT,
	@Status VARCHAR(10),
	@InitialAmount INT,
	@RequestedAt DATETIME
AS
BEGIN
	INSERT INTO RestockRequest (RunnerID, BinID, Status, InitialAmount, RequestedAt)
	OUTPUT INSERTED.RequestID
	VALUES
		(@RunnerID, @BinID, @Status, @InitialAmount, @RequestedAt);
END
GO

CREATE OR ALTER PROCEDURE sp_FinishRestockRequest
    @RequestID INT,
    @Status VARCHAR(20),
    @RefilledAt DATETIME,
    @RefillAmount INT,
    @NewAmount INT,
    @CompletedAt DATETIME
AS
BEGIN
    UPDATE RestockRequest
		SET RefilledAt = @RefilledAt,
			Status = @Status,
			RefillAmount = @RefillAmount,
			NewAmount = @NewAmount,
			CompletedAt = @CompletedAt
		WHERE RequestID = @RequestID;
END
GO

CREATE OR ALTER PROCEDURE sp_RefillBin
    @BinID INT,
    @NewAmount INT,
    @LastRestock DATETIME
AS
BEGIN
    UPDATE Bin
		SET CurrentCount = @NewAmount,
			LastRestock = @LastRestock
		WHERE BinID = @BinID;
END
GO

CREATE OR ALTER PROCEDURE sp_ConsumePartFromBin
    @WorkstationID INT
AS
BEGIN
    UPDATE Bin
		SET CurrentCount = CurrentCount - 1
		WHERE WorkstationID = @WorkstationID
		AND CurrentCount > 0;
END
GO

CREATE OR ALTER PROCEDURE sp_InsertFinishedLamp
	@Status VARCHAR(20),
    @EmployeeID INT,
    @WorkstationID INT,
	@AssemblyDuration INT,
    @StartedAt DATETIME,
	@CompletedAt DATETIME
AS
BEGIN
    INSERT INTO 
        LampAssembly (Status, AssemblingEmployeeID, WorkstationID, AssemblyDurationInSeconds, AssemblyStartedAt, AssemblyCompletedAt)
	VALUES
        (@Status, @EmployeeID, @WorkstationID, @AssemblyDuration, @StartedAt, @CompletedAt);
END
GO

-- VIEWS

CREATE OR ALTER VIEW vw_LowBins
AS
SELECT
    b.BinID,
    b.WorkstationID,
    b.PartID,
    p.Name AS PartName,
    b.CurrentCount,
    b.LowThreshold,
    b.MaxCapacity
FROM Bin b
INNER JOIN Part p ON b.PartID = p.PartID
WHERE b.CurrentCount <= b.LowThreshold;
GO

CREATE OR ALTER VIEW vw_AndonDisplay
AS
SELECT
    w.WorkstationID,
    w.StationCode,
    p.PartID,
    p.Name AS PartName,
    b.CurrentCount,
    b.MaxCapacity,
    b.LowThreshold,
    CASE
        WHEN b.CurrentCount <= b.LowThreshold THEN 1
        ELSE 0
    END AS IsLow
FROM Workstation w
INNER JOIN Bin b ON w.WorkstationID = b.WorkstationID
INNER JOIN Part p ON b.PartID = p.PartID;
GO

-- TRIGGERS

CREATE OR ALTER TRIGGER tr_CreateRestockRequestWhenBinLow
ON Bin
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO RestockRequest (RunnerID, BinID, Status, InitialAmount, RequestedAt)
    SELECT
        (
            SELECT TOP 1 EmployeeID
            FROM Employee
            WHERE Role = 'runner'
            ORDER BY EmployeeID
        ) AS RunnerID,
        i.BinID,
        'processing',
        i.CurrentCount,
        GETDATE()
    FROM inserted i
    INNER JOIN deleted d ON i.BinID = d.BinID
    WHERE i.CurrentCount <= i.LowThreshold
      AND d.CurrentCount > d.LowThreshold
      AND NOT EXISTS
      (
          SELECT 1
          FROM RestockRequest r
          WHERE r.BinID = i.BinID
            AND r.Status = 'processing'
      );
END
GO

-- FUNCTIONS

CREATE OR ALTER FUNCTION fn_GetRefillAmount(@BinID INT)
RETURNS INT
AS
BEGIN
    DECLARE @RefillAmount INT;

    SELECT @RefillAmount = p.StartingBinCapacity
    FROM Bin b
    INNER JOIN Part p ON b.PartID = p.PartID
    WHERE b.BinID = @BinID;

    RETURN @RefillAmount;
END
GO

--==================================================================
USE AssemblyFactoryDatabase;
GO

-- check tables
SELECT * FROM LampAssembly;
SELECT * FROM Bin;
SELECT * FROM Workstation;
SELECT * FROM Configuration;
SELECT * FROM RestockRequest;

-- insert order quantity once
IF NOT EXISTS (
    SELECT * FROM Configuration 
    WHERE ConfigurationKey = 'OrderQuantity'
)
BEGIN
    INSERT INTO Configuration (ConfigurationKey, ConfigurationValue, Description)
    VALUES ('OrderQuantity', '100', 'Total lamps to produce');
END
GO

