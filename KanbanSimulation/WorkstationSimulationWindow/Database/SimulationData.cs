using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using WorkstationSimulationWindow.Model;

namespace WorkstationSimulationWindow.Database
{
	internal class SimulationData
	{
		private string connectionString;

		public SimulationData(string connectionString)
		{
			this.connectionString = connectionString;
		}

		public async Task<ConfigData> GetConfigData()
		{
			ConfigData configData = new ConfigData();

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					string query = @"
						SELECT 
							ConfigurationKey,
							ConfigurationValue
						FROM Configuration
						ORDER BY ConfigurationKey";
					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
						{
							while (await reader.ReadAsync())
							{
								string key = reader["ConfigurationKey"].ToString() ?? "";
								string value = reader["ConfigurationValue"].ToString() ?? "";

								switch (key)
								{
									case "SimulationTimeScale":
										configData.TimeScale = Convert.ToInt32(value);
										break;

									case "OrderQuantity":
										configData.OrderQuantity = Convert.ToInt32(value);
										break;

									case "LowBinThreshold":
										configData.LowBinThreshold = Convert.ToInt32(value);
										break;

									case "RunnerRefillIntervalMinutes":
										configData.RunnerRefillIntervalMinutes = Convert.ToInt32(value);
										break;

									case "ExperiencedAssemblySeconds":
										configData.ExperiencedAssemblySeconds = Convert.ToInt32(value);
										break;

									case "AssemblyVariancePercent":
										configData.AssemblyVariancePercent = Convert.ToDecimal(value);
										break;

									case "NewWorkerTimeMultiplier":
										configData.NewWorkerTimeMultiplier = Convert.ToDecimal(value);
										break;

									case "SuperWorkerTimeMultiplier":
										configData.SuperWorkerTimeMultiplier = Convert.ToDecimal(value);
										break;

									case "NewDefectRate":
										configData.NewDefectRate = Convert.ToDecimal(value);
										break;

									case "ExperiencedDefectRate":
										configData.ExperiencedDefectRate = Convert.ToDecimal(value);
										break;

									case "SuperDefectRate":
										configData.SuperDefectRate = Convert.ToDecimal(value);
										break;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get configuration data.", ex);
			}

			return configData;
		}

		public async Task<List<WorkstationData>> GetWorkstationData()
		{
			List<WorkstationData> workstations = new List<WorkstationData>();

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
						SELECT 
							w.WorkstationID,
							w.StationCode,
							e.ExperienceLevel
						FROM Workstation w
						LEFT JOIN Employee e
						ON e.EmployeeID = w.AssignedEmployeeID
						ORDER BY w.StationCode";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
						{
							while (await reader.ReadAsync())
							{
								workstations.Add(new WorkstationData
								{
									WorkstationID = Convert.ToInt32(reader["WorkstationID"]),
									StationCode = reader["StationCode"].ToString() ?? "",
									EmployeeExperienceLevel = reader["ExperienceLevel"].ToString() ?? ""
								});
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get workstations.", ex);
			}

			return workstations;
		}
	}
}
