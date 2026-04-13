/*
 * FILE			         : KanbanData.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-10
 * DESCRIPTION	         : The purpose of this class is to represent a data model to store
 *                         Kanban dashboard values retrieved from the SQL database.
 *                         The properties represent real-time assembly line metrics such as
 *                         order quantity, completed units, defects, stations running and 
 *                         units in progress.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssemblyLineDisplay.Model
{

    public class KanbanData
    {
        //Total number of items required to complete the current order
        public int OrderQuantity { get; set; }

        //Total number of lamps completed
        public int Completed { get; set; }
        
        // Total number of lamps successfully assembled
        public int Pass {  get; set; }

        //Total number of completed lamps that failed quality inspection
        public int Defects { get; set; }

        //Number of workstations currently active in the assembly line
        public int StationsRunning { get; set; }

        //Number of lamps currently being assembled (not yet completed)
        public int InProgress { get; set; }
    }
}
