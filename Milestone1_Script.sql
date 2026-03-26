-- CREATE DATABASE
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name='AssemblyFactoryDatabases')
BEGIN
CREATE DATABASE [AssemblyFactoryDatabases];
END

GO
USE [AssemblyFactoryDatabases];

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
		Status VARCHAR(10) NOT NULL CHECK (Status IN ('Processing', 'Completed')),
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
		ConfigurationKey VARCHAR(50) PRIMARY KEY,
		ConfigurationValue VARCHAR(100) NOT NULL,
		Description Varchar(255)
	)
END

-- TEST DATA FOR MILESTONE 2 SIMULATION

-- EMPLOYEE
INSERT INTO Employee ([FirstName], [LastName], Role, ExperienceLevel) VALUES  
('John','Smith','assembler','experienced'),
('Jane','Doe','assembler','new'),
('Eumee','Garcia','assembler','super'),
('William','Bollard','assembler','new'),
('John','Travolta','assembler','experienced'),
('Jeff','Tieng','runner','experienced'),
('Freddie','Mercury','assembler','experienced');

-- WORKSTATION
INSERT INTO Workstation (StationCode, AssignedEmployeeID) VALUES  
('WS1',1),
('WS2',3),
('WS3',2),
('WS4',4),
('WS5',5);

-- PARTS
INSERT INTO Part ([Name], [Description], [StartingBinCapacity]) VALUES  
('Harness','Wiring harness',55),  
('Reflector','Reflector',35),  
('Housing','Housing',24),  
('Lens','Lens',40),  
('Bulb','Bulb',60),  
('Bezel','Bezel',75);

-- BINS FOR WORKSTATION 1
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
(3,6,75,75,5,NULL),

-- WS4
(4,1,55,55,5,NULL),
(4,2,35,35,5,NULL),
(4,3,24,24,5,NULL),
(4,4,40,40,5,NULL),
(4,5,60,60,5,NULL),
(4,6,75,75,5,NULL),

-- WS5
(5,1,55,55,5,NULL),
(5,2,35,35,5,NULL),
(5,3,24,24,5,NULL),
(5,4,40,40,5,NULL),
(5,5,60,60,5,NULL),
(5,6,75,75,5,NULL);

-- CHECK IF DATA EXISTS
SELECT * FROM Bin;