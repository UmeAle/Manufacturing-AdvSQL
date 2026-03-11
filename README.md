# Requirements
1) A database schema must be developed and implemented representing the database used to support this solution. This must include a configuration table to allow for full configuration of parameters for the simulation. One important parameter will be tocontrol the time scale of the simulation (ie how you represent an hour or minute of real time).

2) Stored procedures, triggers, views and functions should be designed (as appropriate) and created to support all possible activities from within the database.

3) A C# program must be created to represent a single workstation. The purpose of this program is to provide the simulated timing surrounding the creation of a fog lamp. This program may run multiple times simultaneously. For example, three running at the same time would represent the current manual system.

4) A C# program must be created to display a graphic representation of the part counts and status of a single workstation (Andon display) in real time. This visualization must also show a signal for the “runner” to replenish part counts. The number of instances of this program must match the number of workstations running. This visualization must be separate from the simulation in part 3 above.

5) A C# program to display the status of the entire assembly line in real time. This would be in the form of a conventional Kanban display with Order amount, in process amount, number produced and yield. You may also show other information that you see fit to display. The order amount is somewhat arbitrary for the simulation and can be part of the configuration. In reality, this order amount would be provided by another system. You do not have to implement the other system.

6) A C# program to display station status for the runner. This should identify the bins that need replacement. User interface is important.

7) A C# program to maintain the configuration table data. The configuration editor should be scalable and can be as simple as an interactive data grid.

8) You must design the system so multiple computers can be used. For example, each workstation, the assembly system, the runner application, and the database may all be on separate computers.

9) The simulations must be separate from the other applications. The intention is to just switch out the simulation and have the system working with the live assembly line with only configuration changes

# Database Schema
![DB Schema](https://github.com/UmeAle/Manufacturing-AdvSQL/blob/main/AdvancedSQL_Milestone1.png)

# Milestone 1
- Database design complete
- Implementation of Configuration table complete
- Configuration tool complete
- Submit diagrams for database design, script for configuration table and solution for Configuration tool 
