using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkstationSimulationWindow.Database;
using WorkstationSimulationWindow.Model;

namespace WorkstationSimulationWindow.Services
{
	internal class SimulationService
	{
		private string connectionString;
		private SimulationData data;

		public SimulationService(string connectionString)
		{
			this.connectionString = connectionString;
			data = new SimulationData(connectionString);
		}

		public async Task<List<WorkstationData>> GetWorkstations()
		{
			List<WorkstationData> workstations = new List<WorkstationData>();

			workstations = await data.GetWorkstationData();

			return workstations;
		}

		public async Task RunSimulation(string workstationID, string exprienceLevel)
		{

		}
 	}
}
