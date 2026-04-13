/*
 * FILE             : AlertItem.cs
 * PROJECT          : KanbanSimulation - RunnerDisplay
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This class stores information about a restock request
 *					  used in the Runner display.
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
		//Unique ID of the restock request
		public int RequestID { get; set; }

		//ID of the bin that needs refilling
		public int BinID { get; set; }

		// Workstation code where the bin is located
		public string WorkstationCode { get; set; }

		//Name of the part stored in the bin
		public string PartName { get; set; }

		//Current quantity of parts in the bin
		public int CurrentCount { get; set; }

		//Current status of the restock requests
		public string Status { get; set; }

		//Date and time the restock request was created
		public DateTime RequestedAt { get; set; }
	}
}
