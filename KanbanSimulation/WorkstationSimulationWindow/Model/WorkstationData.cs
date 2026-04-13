using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulationWindow.Model
{
	/*
    * CLASS			: WorkstationData
    * DESCRIPTION	: Contains data on workstations
    */
	internal class WorkstationData
	{
		public int WorkstationID {  get; set; }
		public string StationCode { get; set; }
		public string EmployeeExperienceLevel { get; set; }

		public string DisplayText
		{
			get
			{
				string formattedLevel = EmployeeExperienceLevel.Length > 0
					? char.ToUpper(EmployeeExperienceLevel[0]) + EmployeeExperienceLevel.Substring(1).ToLower()
					: "";

				return StationCode + " / " + formattedLevel;
			}
		}
	}
}
