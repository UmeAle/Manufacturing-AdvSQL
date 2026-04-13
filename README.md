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

## Step 4 – Run the Full Kanban Simulation

The simulation consists of multiple applications that work together.
You must run them at the same time to see the full Kanban workflow.

Open the solution in Visual Studio:

KanbanSimulation.sln


### 1. Start the Workstation Simulation
Project:
WorkstationSimulation

Run one or more instances to simulate multiple workstations.

Each instance represents one workstation assembling fog lamps.

When prompted, choose a worker type:

[1] Experienced Worker  
[2] New Worker  
[3] Super Worker  

Each running instance will:
- Consume parts from bins
- Insert LampAssembly records into the database
- Trigger low inventory conditions


### 2. Start the Workstation Andon Display
Project:
WorkstationAndonDisplay

When prompted, enter the workstation code to monitor.
Example:
WS01

Open one Andon display per workstation.

IMPORTANT:
The workstation code must match the workstation used in the simulation.

Example:
If running 2 workstation simulations:
WS01 and WS02

Open:
2 Andon Display windows
Select WS01 and WS02 respectively.

The Andon display shows:
- Current part quantities
- Bin capacity levels
- Red runner signal when parts are low


### 3. Start the Runner Display
Project:
RunnerDisplay

The Runner display shows bins that require refilling.

The runner window will:
- List all active restock requests
- Allow the user to click "Refill"
- Update bin quantities in the database


### 4. Start the Kanban Display
Project:
AssemblyLineDisplay (KanbanDisplay)

Displays overall production status:

Shows:
- Order Quantity
- Total Lamps Produced
- Lamps with Defects
- Yield %
- Stations Running
- Lamps In Progress

This display updates automatically every second.


### 5. (Optional) Start the Configuration Tool
Project:
ConfigurationTool

Allows editing simulation settings stored in the database.

Examples:
- assembly timing
- worker speed multipliers
- order quantity

Changes take effect immediately in the simulation.


---

## Recommended Startup Order

1. Run ConfigurationTool (optional)
2. Run WorkstationSimulation (1 or more instances)
3. Run WorkstationAndonDisplay for each workstation
4. Run RunnerDisplay
5. Run AssemblyLineDisplay (Kanban)

---

## Example Demo Setup

Run the following programs:

WorkstationSimulation (2 instances)
WorkstationAndonDisplay → WS01
WorkstationAndonDisplay → WS02
RunnerDisplay
AssemblyLineDisplay
ConfigurationTool

You should see:

Workstations consuming parts  
Andon displays showing bin levels  
Runner display showing refill requests  
Kanban display showing production totals  

---

## Important Notes

• Each workstation must have its own Andon display window  
• Workstation codes must match across applications  
• All applications must use the same database connection string  
• Database must be created before running the programs  
• Multiple workstation simulations can run simultaneously
