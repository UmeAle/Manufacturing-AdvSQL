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
		private const int SECONDS_IN_MILLISECONDS = 1000;
		private string connectionString;
		private SimulationData data;

		public SimulationService(string connectionString, ConfigData configData)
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

		public async Task RunSimulation(string workstationID, string experienceLevel)
		{
			// Add start status message?

			ConfigData configData = await data.GetConfigData();

			int baseAssemblyTime = GetWorkerAssemblyTime(experienceLevel, configData);
			int finalAssemblyTime = ApplyVariance(baseAssemblyTime, configData.AssemblyVariancePercent);

			int lampsAssembled = 0;

			while (lampsAssembled < configData.OrderQuantity)
			{
				// Add message to status bar here?
				Thread.Sleep(finalAssemblyTime * SECONDS_IN_MILLISECONDS * configData.TimeScale); 
			}
		}

		private int GetWorkerAssemblyTime(string experienceLevel, ConfigData configData)
		{
			decimal multiplier = 1.00M;

			switch (experienceLevel)
			{
				case "New":
					multiplier = configData.NewWorkerTimeMultiplier;
					break;

				case "Experienced":
					break;

				case "Super":
					multiplier = configData.SuperWorkerTimeMultiplier;
					break;

				default:
					break;

			}

			return (int)Math.Round(configData.ExperiencedAssemblySeconds * multiplier);
		}

		private int ApplyVariance(int baseAssemblyTime, decimal variancePercent)
		{
			Random random = new Random();

			decimal varianceFraction = variancePercent / 100M;

			decimal randomFactor = (decimal)(random.NextDouble() * 2.0 - 1.0);

			decimal adjustedTime = baseAssemblyTime * (1 + (randomFactor * varianceFraction));

			return (int)Math.Round(adjustedTime);
		}
	}
}
