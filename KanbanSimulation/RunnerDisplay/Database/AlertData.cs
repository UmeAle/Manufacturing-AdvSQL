using Microsoft.Data.SqlClient;
using RunnerDisplay.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace RunnerDisplay.Database
{
	internal class AlertData
	{
		private string connectionString;

		public AlertData(string connectionString)
		{
			this.connectionString = connectionString;
		}

		public async Task<List<AlertItem>> QueryAlerts()
		{
			List<AlertItem> queriedAlerts = new List<AlertItem>();

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();


					/*
					 * SQL QUERY
					 * 
					 * This queries from the restock requests found within the database to look for the bins to be refilled
					 */
					string query = @"
					SELECT 
						r.RequestID,
						r.BinID,
						w.StationCode,
						p.Name AS PartName,
						b.CurrentCount,
						r.Status,
						r.RequestedAt
					FROM RestockRequest r
					JOIN Bin b ON r.BinID = b.BinID
					JOIN Workstation w ON b.WorkstationID = w.WorkstationID
					JOIN Part p ON b.PartID = p.PartID
					WHERE r.Status = 'processing'
					ORDER BY r.RequestedAt";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						//Execute query and read results row by row
						using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
						{
							while (await reader.ReadAsync())
							{
								// Each object represents one alert on the Andon display
								queriedAlerts.Add(new AlertItem
								{
									RequestID = Convert.ToInt32(reader["RequestID"]),
									BinID = Convert.ToInt32(reader["BinID"]),
									WorkstationCode = reader["StationCode"].ToString() ?? "",
									PartName = reader["PartName"].ToString() ?? "",
									CurrentCount = Convert.ToInt32(reader["CurrentCount"]),
									Status = reader["Status"].ToString() ?? "",
									RequestedAt = Convert.ToDateTime(reader["RequestedAt"])
								});
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get queries.", ex);
			}

			return queriedAlerts;
		}

		/*
        * FUNCTION	    : GetTargetBinCapacity
        * DESCRIPTION	: Gets the refill amount through the use of the starting capacity of a bin.
        * PARAMETERS	: int binID                 : Bin identifier
        *                 
        * RETURNS		: int startingCapacity      : The starting amount of parts a bin has
        */
		public async Task<int> GetTargetBinCapacity(int binID)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"SELECT dbo.fn_GetRefillAmount(@BinID)";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@BinID", binID);

						object? result = await cmd.ExecuteScalarAsync();

						if (result == null || result == DBNull.Value)
						{
							throw new Exception($"No starting bin capacity for Bin ID '{binID}'.");
						}

						return Convert.ToInt32(result);
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get target bin capacity for Bin ID '{binID}'.", ex);
			}
		}

		/*
        * FUNCTION	    : GetCurrentBinAmount
        * DESCRIPTION	: Gets the amount of parts inside a workstation bin from the database.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 
        * RETURNS		: int currentPartCount      : The amount of parts inside a bin
        */
		public async Task<int> GetCurrentBinAmount(int binID)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"SELECT CurrentCount 
                             FROM Bin 
                             WHERE BinID = @BinID";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@BinID", binID);

						object? result = await cmd.ExecuteScalarAsync();

						if (result == null || result == DBNull.Value)
						{
							throw new Exception($"No current part count for Bin ID '{binID}'.");
						}

						return Convert.ToInt32(result);
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get current part count for Bin ID '{binID}'.", ex);
			}
		}

		/*
        * FUNCTION	    : ProcessRefill
        * DESCRIPTION	: Updates the bin referenced by the restock request.
        * PARAMETERS	: int binID					: Bin ID needed to be refilled
        *				  int restockRequestID		: The restock request that needs to be fulfilled
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 int refillAmount          : The amount of parts used to refill the bin
        *                 
        * RETURNS		: NONE
        */
		public async Task ProcessRefill(int binID, int restockRequestID, int initialBinAmount, int refillAmount)
		{
			int newAmount = initialBinAmount + refillAmount;
			DateTime completedAt = DateTime.UtcNow;

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				await conn.OpenAsync();

				using (SqlTransaction transaction = conn.BeginTransaction())
				{
					try
					{
						using (SqlCommand cmd = new SqlCommand("sp_RefillBin", conn, transaction))
						{
							cmd.CommandType = CommandType.StoredProcedure;
							cmd.Parameters.AddWithValue("@NewAmount", newAmount);
							cmd.Parameters.AddWithValue("@LastRestock", completedAt);
							cmd.Parameters.AddWithValue("@BinID", binID);

							int refillRows = await cmd.ExecuteNonQueryAsync();

							if (refillRows != 1)
							{
								throw new Exception($"Failed to refill Bin ID '{binID}'.");
							}
						}

						using (SqlCommand requestCmd = new SqlCommand("sp_FinishRestockRequest", conn, transaction))
						{
							requestCmd.CommandType = CommandType.StoredProcedure;
							requestCmd.Parameters.AddWithValue("@RefilledAt", completedAt);
							requestCmd.Parameters.AddWithValue("@Status", "completed");
							requestCmd.Parameters.AddWithValue("@RefillAmount", refillAmount);
							requestCmd.Parameters.AddWithValue("@NewAmount", newAmount);
							requestCmd.Parameters.AddWithValue("@CompletedAt", completedAt);
							requestCmd.Parameters.AddWithValue("@RequestID", restockRequestID);

							int requestRows = await requestCmd.ExecuteNonQueryAsync();

							if (requestRows != 1)
							{
								throw new Exception($"Failed to complete restock request ID '{restockRequestID}'.");
							}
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
	}
}
