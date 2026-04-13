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

		/*
        * FUNCTION	    : CancelLampAssembly
        * DESCRIPTION	: Cancels the lamp assembly if the operation is cancelled
        * PARAMETERS     : int lampID : Specifies the lamp to be cancelled
        */
		public async Task CancelLampAssembly(int lampID)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
						DELETE FROM LampAssembly
						WHERE LampID = @LampID
						AND Status = 'in_progress';";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@LampID", lampID);

						int rowsAffected = await cmd.ExecuteNonQueryAsync();

						if (rowsAffected != 1)
						{
							throw new Exception($"Failed to cancel lamp ID '{lampID}'.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to cancel lamp assembly for lamp ID '{lampID}'.", ex);
			}
		}

		/*
        * FUNCTION	    : GetTotalLampCount
        * DESCRIPTION	: Gets the total count of lamps assembled
        */
		public async Task<int> GetTotalLampCount()
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
                        SELECT COUNT(*)
                        FROM LampAssembly
                        WHERE Status LIKE 'completed%';";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						return Convert.ToInt32(await cmd.ExecuteScalarAsync());
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get total lamp count.", ex);
			}
		}

		/*
        * FUNCTION	    : GetConfigData
        * DESCRIPTION	: Gets the configuration data from the configuration table
        * 
        * RETURNS		: ConfigData configData
        */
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
										configData.TimeScale = Convert.ToDecimal(value);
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

		/*
        * FUNCTION	    : GetWorkstationData
        * DESCRIPTION	: Gets the configuration data from the configuration table
        * 
        * RETURNS		: List<WorkstationData> workstations
        */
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

		/*
        * FUNCTION	    : StartLampAssembly
        * DESCRIPTION	: Starts the lamp assembly process inside the database
        * PARAMETERS	: int workstationID		: Specified workstation
        *				  int assemblyDuration	: Amount of seconds used for assembly
        *				  
        * RETURNS		: int lampID
        */
		public async Task<int> StartLampAssembly(int workstationID, int assemblyDuration)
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

						string query = @"
							INSERT INTO LampAssembly
								(Status, AssemblingEmployeeID, WorkstationID, AssemblyDurationInSeconds, AssemblyStartedAt, AssemblyCompletedAt)
							OUTPUT INSERTED.LampID
							VALUES
								(@Status, @EmployeeID, @WorkstationID, @AssemblyDuration, @StartedAt, NULL);";

						using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
						{
							cmd.Parameters.AddWithValue("@Status", "in_progress");
							cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
							cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
							cmd.Parameters.AddWithValue("@AssemblyDuration", assemblyDuration);
							cmd.Parameters.AddWithValue("@StartedAt", DateTime.UtcNow);

							int lampID = Convert.ToInt32(await cmd.ExecuteScalarAsync());

							await transaction.CommitAsync();
							return lampID;
						}
					}
					catch
					{
						await transaction.RollbackAsync();
						throw;
					}
				}
			}
		}

		/*
        * FUNCTION	    : CompleteLampAssembly
        * DESCRIPTION	: Inserts the record of a newly assembled lamp.
        * PARAMETERS	: int lampID				: The ID of the lamp which was in progress
        *                 string lampStatus             : The outcome of the lamp after the defect rate
        */
		public async Task CompleteLampAssembly(int lampID, string lampStatus)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				await conn.OpenAsync();

				string query = @"
					UPDATE LampAssembly
					SET Status = @Status,
						AssemblyCompletedAt = @CompletedAt
					WHERE LampID = @LampID
					  AND Status = 'in_progress';";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@Status", lampStatus);
					cmd.Parameters.AddWithValue("@CompletedAt", DateTime.UtcNow);
					cmd.Parameters.AddWithValue("@LampID", lampID);

					int rows = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());

					if (rows != 1)
					{
						throw new Exception($"Failed to complete lamp ID '{lampID}'.");
					}
				}
			}
		}

		/*
        * FUNCTION	    : CanAssembleLamp
        * DESCRIPTION	: Checks if a lamp can assembled
        * PARAMETERS	: int workstationID			: Specified workstation to check
        *                  
        * RETURNS		: Returns a signal if enough bins are present
        */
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
        * FUNCTION	    : GetEmployeeIDFromWorkstation
        * DESCRIPTION	: Gets the ID of employee assigned to the workstation.
        * PARAMETERS	: int workstationID				: Workstation identifier
        *				  SqlConnection conn			: The connection to the database
        *				  SqlTransaction transaction	: The transaction for commits and rollback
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
