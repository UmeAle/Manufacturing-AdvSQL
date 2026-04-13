/*
 * FILE			         : AndonData.cs
 * PROJECT		         : KanbanSimulation - WorkstationAndonDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to store the workstation
 *                         inventory information used by the Andon display.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationAndonDisplay.Model
{
    internal class AndonData
    {
        //Unique identifier for workstation
        public int WorkstationID { get; set; }

        //Workstation code 
        public string StationCode { get; set; } = "";

        //Unique identifier for part
        public int PartID { get; set; }

        //Name of part stored in bin
        public string PartName { get; set; } = "";

        //Current quantity of parts in bin
        public int CurrentCount { get; set; }

        //Maximum bin capacity 
        public int MaxCapacity { get; set; }

        //Threshold value indicating low inventory
        public int LowThreshold { get; set; }

        //Indicates whether bin quantity is below threshold
        public bool IsLow { get; set; }
    }
}
