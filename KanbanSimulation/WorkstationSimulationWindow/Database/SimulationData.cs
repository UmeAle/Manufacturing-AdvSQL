using System;
using System.Collections.Generic;
using System.Data;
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
		private const int PRESET_BIN_AMOUNT = 6;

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
					await conn.OpenAsync();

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
									case "TimeScale":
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

		public async Task ProcessLampAssembly(int workstationID, int assemblyTime, string experienceLevel, string lampStatus)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				await conn.OpenAsync();

				using (SqlTransaction transaction = conn.BeginTransaction())
				{
					try
					{
						int employeeID = await GetEmployeeIDFromWorkstation(workstationID, conn, transaction);

						await UpdateParts(workstationID, conn, transaction);

						bool inserted = await InsertNewLamp(
							employeeID,
							workstationID,
							lampStatus,
							assemblyTime,
							conn,
							transaction);

						if (!inserted)
						{
							throw new Exception("Failed to insert new lamp.");
						}

						await transaction.CommitAsync();
					}
					catch
					{
						await transaction.RollbackAsync();
						throw;
					}
				}
			}
		}

		public async Task<bool> CanAssembleLamp(int workstationID)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				await conn.OpenAsync();

				string query = @"SELECT COUNT(*)
                         FROM Bin
                         WHERE WorkstationID = @WorkstationID
                         AND CurrentCount > 0";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@WorkstationID", workstationID);

					int availableBins = Convert.ToInt32(await cmd.ExecuteScalarAsync());

					return availableBins == 6;
				}
			}
		}

		/*
        * FUNCTION	    : InsertNewLamp
        * DESCRIPTION	: Inserts the record of a newly assembled lamp.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int employeeID            : The ID of the employee who assembled the lamp
        *                 int workstationID         : Workstation identifier
        *                 string status             : The outcome of the lamp after the defect rate
        *                 int assemblyDuration      : The total time of assembly with the multiplier
        *                 
        * RETURNS		: A bool which indicates success if 1 row was changed on the database and fail if otherwise
        */
		public async Task<bool> InsertNewLamp(int employeeID, int workstationID, string lampStatus, int assemblyDuration, SqlConnection conn, SqlTransaction transaction)
		{
			DateTime completedAt = DateTime.UtcNow;
			DateTime startedAt = completedAt.AddSeconds(-assemblyDuration);
			try
			{
				using (SqlCommand cmd = new SqlCommand("sp_InsertFinishedLamp", conn, transaction))
				{
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.Parameters.AddWithValue("@Status", lampStatus);
					cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
					cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
					cmd.Parameters.AddWithValue("@AssemblyDuration", assemblyDuration);
					cmd.Parameters.AddWithValue("@StartedAt", startedAt);
					cmd.Parameters.AddWithValue("@CompletedAt", completedAt);

					await cmd.ExecuteNonQueryAsync();

					return true;
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to insert new lamp assembly record.", ex);
			}
		}

		/*
        * FUNCTION	    : GetEmployeeIDFromWorkstation
        * DESCRIPTION	: Gets the ID of employee assigned to the workstation.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 
        * RETURNS		: int employeeID            : The ID of employee assigned to the workstation
        */
		public async Task<int> GetEmployeeIDFromWorkstation(int workstationID, SqlConnection conn, SqlTransaction transaction)
		{
			try
			{
				string query = @"SELECT AssignedEmployeeID
                        FROM Workstation
                        WHERE WorkstationID = @WorkstationID";

				using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
				{
					cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
					object result = await cmd.ExecuteScalarAsync();

					if (result == null || result == DBNull.Value)
					{
						throw new Exception($"No assigned employee found for workstation ID '{workstationID}'.");
					}

					if (!int.TryParse(result.ToString(), out int employeeID))
					{
						throw new Exception($"Workstation ID '{workstationID}' employee ID is not an integer.");
					}

					return employeeID;
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get Employee ID from Workstation ID '{workstationID}'.", ex);
			}
		}

		/*
		* FUNCTION      : UpdateParts
		* DESCRIPTION   : Validates that the workstation has enough available parts
		*                 to assemble one lamp, then consumes one part from each bin.
		*                 This method uses the existing connection and transaction
		*                 from the full lamp assembly process.
		* PARAMETERS    : int workstationID              : Workstation identifier
		*                 SqlConnection conn             : Existing open SQL connection
		*                 SqlTransaction transaction     : Existing SQL transaction
		*
		* RETURNS       : NONE
		*/
		private async Task UpdateParts(int workstationID, SqlConnection conn, SqlTransaction transaction)
		{
			try
			{
				string binQuery = @"SELECT COUNT(*)
                            FROM Bin
                            WHERE WorkstationID = @WorkstationID
                            AND CurrentCount > 0";

				using (SqlCommand checkCmd = new SqlCommand(binQuery, conn, transaction))
				{
					checkCmd.Parameters.AddWithValue("@WorkstationID", workstationID);

					int availableBins = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());

					if (availableBins < PRESET_BIN_AMOUNT)
					{
						throw new Exception(
							$"Workstation ID '{workstationID}' does not have enough part bins to assemble a lamp.");
					}
				}

				using (SqlCommand consumeCmd = new SqlCommand("sp_ConsumePartFromBin", conn, transaction))
				{
					consumeCmd.CommandType = CommandType.StoredProcedure;
					consumeCmd.Parameters.AddWithValue("@WorkstationID", workstationID);

					int rowsAffected = await consumeCmd.ExecuteNonQueryAsync();

					if (rowsAffected != PRESET_BIN_AMOUNT)
					{
						throw new Exception(
							$"Expected to update {PRESET_BIN_AMOUNT} bins for Workstation ID '{workstationID}', but {rowsAffected} rows were updated.");
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Error updating parts for Workstation ID '{workstationID}'.", ex);
			}
		}
	}
}
