using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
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

							}
						}
					}
				}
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
