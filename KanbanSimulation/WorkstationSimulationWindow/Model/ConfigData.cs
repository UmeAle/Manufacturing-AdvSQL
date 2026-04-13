using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulationWindow.Model
{
	/*
    * CLASS			: ConfigData
    * DESCRIPTION	: Contains data on configuration settings from the configuration table
    */
	internal class ConfigData
	{
		public decimal TimeScale { get; set; }
		public int OrderQuantity { get; set; }
		public int LowBinThreshold { get; set; }
		public int RunnerRefillIntervalMinutes { get; set; }
		public int ExperiencedAssemblySeconds { get; set; }
		public decimal AssemblyVariancePercent { get; set; }
		public decimal NewWorkerTimeMultiplier { get; set; }
		public decimal SuperWorkerTimeMultiplier { get; set; }
		public decimal NewDefectRate { get; set; }
		public decimal ExperiencedDefectRate { get; set; }
		public decimal SuperDefectRate { get; set; }
	}
}
