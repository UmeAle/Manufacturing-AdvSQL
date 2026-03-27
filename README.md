# Kanban Manufacturing Simulation

## Overview
This project simulates a **Kanban-based fog lamp assembly system** using SQL Server and C#.

The simulation models:
- Workstations assembling fog lamps
- Parts being consumed from bins
- Low inventory detection
- Automatic restock request creation
- Configurable simulation timing

The goal is to demonstrate how a database-backed Kanban workflow can support manufacturing automation.

---

## Requirements

Before running the simulation, ensure you have:

- SQL Server (SSMS)
- Visual Studio
- .NET Framework installed
- Local database access

---

## Step 1 – Create the Database
1. Open **SQL Server Management Studio (SSMS)**

2. Open the script file:
KanbanSimulation_Database.sql

3. Ensure the script connects to your local SQL Server instance.
Example server names:
JEP
UMEE

4. Execute the script.
The script will create:

- Database
- Tables
- Stored Procedures
- Views
- Triggers
- Functions
- Test data

---

## Step 2 – Verify Connection String
Open: WorkstationSimulation/App.config


Ensure the connection string matches your SQL Server instance:

```xml
<connectionStrings>
    <add name="connectionString"
         connectionString="Server=YOUR_SERVER_NAME;Database=AssemblyFactoryDatabase;Trusted_Connection=True;"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```
Example: 
```
Server=UMEE;Database=AssemblyFactoryDatabase;Trusted_Connection=True;
```
## Step 3 – Run the Simulation
1. Open the solution in Visual Studio:
KanbanSimulation.sln
2. Set the startup project:
WorkstationSimulation
3. Run the program

## Step 4 – Provide User Input
The program will prompt for input. Enter a valid option.
```
Select worker type
[1] Experienced Worker
[2] New Worker
[3] Super Worker
```

## Simulation Behavior
During execution, the program:

Simulates lamp assembly time
Consumes parts from bins
Inserts lamp records into database
Detects low inventory
Automatically creates restock requests

Example output:
```
Workstation 1 assembling lamp for 60 seconds...
New lamp assembled and record inserted.
```

## Refill Cycle Prompt (Runner)
The simulation includes a refill cycle every 5 minutes.
To demonstrate the refill prompt immediately:
1. Open: SimulationService.cs
2. Locate:
```
Thread.Sleep(workerAssemblyTime * MILLISECONDS_PER_SECOND);
```
3. Comment out that line

Example prompt:
```
A 5-minute timer is about to trigger for the refill cycle with the associated runner.
Do you want to skip the refill period? (Y/N)
```

## Check Results in SQL Server
After running the simulation, verify database updates:
SELECT * FROM LampAssembly;
SELECT * FROM Bin;
SELECT * FROM RestockRequest;

# Configuration Values
Simulation timing is controlled using the Configuration table.
Example configuration keys:

| Key	Description | Description | 
| :--- | ---: | 
| AssemblyTimeBaseline | 	Base assembly time |
| ExperiencedMultiplier | 	Experienced worker speed | 
| NewMultiplier	 | 	Slower worker speed | 
| SuperMultiplier	 | 	Faster worker speed | 
Values can be edited using the Configuration Tool.

# Project Structure
### ConfigurationTool
Allows editing simulation settings stored in the database.

### WorkstationSimulation
Simulates fog lamp production and updates the database.

## Notes
- Multiple instances of WorkstationSimulation can be run to simulate multiple assembly stations.
- Database must be created before running the simulation.
- Simulation speed can be adjusted through configuration values.

---
# Assignment Requirements
1) A database schema must be developed and implemented representing the database used to support this solution. This must include a configuration table to allow for full configuration of parameters for the simulation. One important parameter will be tocontrol the time scale of the simulation (ie how you represent an hour or minute of real time).

2) Stored procedures, triggers, views and functions should be designed (as appropriate) and created to support all possible activities from within the database.

3) A C# program must be created to represent a single workstation. The purpose of this program is to provide the simulated timing surrounding the creation of a fog lamp. This program may run multiple times simultaneously. For example, three running at the same time would represent the current manual system.

4) A C# program must be created to display a graphic representation of the part counts and status of a single workstation (Andon display) in real time. This visualization must also show a signal for the “runner” to replenish part counts. The number of instances of this program must match the number of workstations running. This visualization must be separate from the simulation in part 3 above.

5) A C# program to display the status of the entire assembly line in real time. This would be in the form of a conventional Kanban display with Order amount, in process amount, number produced and yield. You may also show other information that you see fit to display. The order amount is somewhat arbitrary for the simulation and can be part of the configuration. In reality, this order amount would be provided by another system. You do not have to implement the other system.

6) A C# program to display station status for the runner. This should identify the bins that need replacement. User interface is important.

7) A C# program to maintain the configuration table data. The configuration editor should be scalable and can be as simple as an interactive data grid.

8) You must design the system so multiple computers can be used. For example, each workstation, the assembly system, the runner application, and the database may all be on separate computers.

9) The simulations must be separate from the other applications. The intention is to just switch out the simulation and have the system working with the live assembly line with only configuration changes

### Database Schema
![DB Schema](https://github.com/UmeAle/Manufacturing-AdvSQL/blob/main/AdvancedSQL_Milestone1.png)

### Milestone 1
- Database design complete
- Implementation of Configuration table complete
- Configuration tool complete
- Submit diagrams for database design, script for configuration table and solution for Configuration tool

### MILESTONE 2
- Database implemented with any changes recommended from Milestone 1
- Simulation complete
- Does not include visualizations
- Submit scripts for the database, and solutions for Configuration tool, and workstation
simulation
