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

namespace RunnerDisplay.Model
{
    class AlertItem
    {
		public int RequestID { get; set; }
		public int BinID { get; set; }
		public string WorkstationCode { get; set; }
		public string PartName { get; set; }
		public int CurrentCount { get; set; }
		public string Status { get; set; }
		public DateTime RequestedAt { get; set; }
	}
}
