/*
 * FILE             : AndonItem.cs
 * PROJECT          : KanbanSimulation - Andon Display
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This class represents a single Andon alert item.
 *                    Each object stores information about a workstation
 *                    that requires parts replenishment.
 *                    The data is retrieved from the database and displayed
 *                    in the Andon UI.
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationAndonDisplay.Model
{
    class AlertItem
    {
        //Name of the Workstation requesting parts
        public string Workstation {  get; set; }

        //Name of the part that is running low
        public string PartName { get; set; }

        //Current quantity of the part remaining in the bin
        public int CurrentCount { get; set; }
    }
}
