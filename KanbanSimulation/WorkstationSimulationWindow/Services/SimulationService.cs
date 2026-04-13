using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkstationSimulationWindow.Database;
using WorkstationSimulationWindow.Model;

/*
 * FILE             : SimulationService.cs
 * PROJECT          : KanbanSimulation - RunnerDisplay
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This file is the simulation window
 */

namespace WorkstationSimulationWindow.Services
{
	internal class SimulationService
	{
		private const int SECONDS_IN_MILLISECONDS = 1000;
		private string connectionString;
		private SimulationData data;
		private bool isRunning = false;

		public SimulationService(string connectionString)
		{
			this.connectionString = connectionString;
			data = new SimulationData(connectionString);
		}

		/*
       * FUNCTION	    : GetWorkstations
       * DESCRIPTION	: Gets the count of workstations.                
       * RETURNS		: int workstations
       */
		public async Task<List<WorkstationData>> GetWorkstations()
		{
			List<WorkstationData> workstations = new List<WorkstationData>();

			workstations = await data.GetWorkstationData();

			return workstations;
		}

		/*
       * FUNCTION	    : RunSimulationLoop
       * DESCRIPTION	: Wrapper function to run the whole simulation.                
       * PARAMETERS		: int workstationID				      : Specifies the workstationID
       *				  string experienceLevel			  : The experience level of the employee
       *				  CancellationToken cancellationToken : Flag for cancellation
       */
		public async Task RunSimulationLoop(int workstationID, string experienceLevel, CancellationToken cancellationToken)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
                if (await IsOrderComplete())
                {
                    break;
                }

                bool canAssemble = await data.CanAssembleLamp(workstationID);

				if (!canAssemble)
				{
					await Task.Delay(250, cancellationToken);
					continue;
				}

				ConfigData configData = await data.GetConfigData();

				int baseAssemblyTime = GetWorkerAssemblyTime(experienceLevel, configData);
				int finalAssemblyTime = ApplyVariance(baseAssemblyTime, configData.AssemblyVariancePercent);

				// Reserve parts and insert in_progress row
				int lampID = await data.StartLampAssembly(workstationID, finalAssemblyTime);

				try
				{
					int millisecondsDelay = (int)Math.Round(finalAssemblyTime * SECONDS_IN_MILLISECONDS * configData.TimeScale);

					//await Task.Delay(250, cancellationToken);
					await Task.Delay(millisecondsDelay, cancellationToken);

					string lampStatus = CreateLampStatus(experienceLevel, configData);

					await data.CompleteLampAssembly(lampID, lampStatus);
				}
				catch (OperationCanceledException)
				{
					await data.CancelLampAssembly(lampID);
					throw;
				}
			}
		}

		public async Task<bool> IsOrderComplete()
		{
			ConfigData configData = await data.GetConfigData();

			int orderQuantity = configData.OrderQuantity;
			int completed = await data.GetTotalLampCount();

			return completed >= orderQuantity;
		}

		/*
		* ========================================================================
		* 
		* 
		*							LAMP CREATION PROCESS
		* 
		* 
		* ========================================================================
		*/

		/*
        * FUNCTION	    : CreateLampStatus
        * DESCRIPTION	: Checks the outcome of the created lamp is with
        *                 employee experience level factored in for defect rates.
        * PARAMTERS     : string experienceLevel    : Employee experience level
        *				  ConfigData configData		: Object containing configuration data
        * 
        * RETURNS		: A string based on if the assembly was a success or failure
        */
		private string CreateLampStatus(string experienceLevel, ConfigData configData)
		{
			Random random = new Random();

			decimal failRate = GetFailureRate(experienceLevel, configData);
			decimal successRoll = (decimal)random.NextDouble();

			if (successRoll < failRate)
			{
				return "completed_fail";
			}

			return "completed_pass";
		}

		/*
        * FUNCTION	    : GetFailureRate
        * DESCRIPTION	: Gets the defect rate of each employee experience level
        * PARAMTERS     : string experienceLevel    : Employee experience level
        *				  ConfigData configData		: Object containing configuration data
        *				  
        * RETURNS		: decimal defectRate        : The defect rate of the final product
        */
		private decimal GetFailureRate(string experienceLevel, ConfigData configData)
		{
			decimal defectRate;

			switch (experienceLevel)
			{
				case "new":
					defectRate = configData.NewDefectRate;
					break;

				case "experienced":
					defectRate = configData.ExperiencedDefectRate;
					break;

				case "super":
					defectRate = configData.SuperDefectRate;
					break;

				default:
					throw new Exception("No employee experience detected.");
			}

			return defectRate;
		}

		/*
        * FUNCTION	    : GetAssemblyTimeMultiplier
        * DESCRIPTION	: Gets the multiplier for the assembly time
        * PARAMTERS     : string experienceLevel    : Employee experience level
        *				  ConfigData configData		: Object containing configuration data
        *				  
        * RETURNS		: Returns assembly time along multiplied with the multiplier
        */
		private int GetWorkerAssemblyTime(string experienceLevel, ConfigData configData)
		{
			decimal multiplier = 1.00M;

			switch (experienceLevel.ToLower())
			{
				case "new":
					multiplier = configData.NewWorkerTimeMultiplier;
					break;

				case "experienced":
					break;

				case "super":
					multiplier = configData.SuperWorkerTimeMultiplier;
					break;

				default:
					break;

			}

			return (int)Math.Round(configData.ExperiencedAssemblySeconds * multiplier);
		}

		/*
        * FUNCTION	    : ApplyVariance
        * DESCRIPTION	: Applies the variance value to the assembly time
        * PARAMTERS     : int baseAssemblyTime		: The assembly time without variance
        *				  decimal variancePercent	: The percentage of variance
        *				  
        * RETURNS		: Returns assembly time with the variance applied
        */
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
