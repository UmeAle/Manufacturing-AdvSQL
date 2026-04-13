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

				SqlCommand cmd = new SqlCommand(query, conn);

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

			return queriedAlerts;
		}

		/*
        * FUNCTION	    : GetRefillAmount
        * DESCRIPTION	: Gets the refill amount through the use of the starting capacity of a bin.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 
        * RETURNS		: int startingCapacity      : The starting amount of parts a bin has
        */
		public async Task<int> GetRefillAmount(int binID)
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
							MessageBox.Show($"No starting bin capacity for Bin ID '{binID}'.",
								"Starting Capacity Error",
								MessageBoxButton.OK);
						}

						if (!int.TryParse(result.ToString(), out int refillAmount))
						{
							MessageBox.Show($"Bin ID starting capacity '{result}' is not an integer.", 
								"Starting Capacity Error", 
								MessageBoxButton.OK);
						}

						return refillAmount;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to get refill amount for Bin ID '{binID}': {ex}.",
						"Refill Amount Error",
						MessageBoxButton.OK);
				return -1;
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
							MessageBox.Show($"No current part count for Bin ID '{binID}'.",
								"Part Count Error",
								MessageBoxButton.OK);

							return -1;
						}

						if (!int.TryParse(result.ToString(), out int currentPartCount))
						{
							MessageBox.Show($"Bin ID current part count '{result}' is not an integer.",
								"Part Count Error",
								MessageBoxButton.OK);
						}

						return currentPartCount;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to get current part count for Bin ID '{binID}': {ex}",
					"Part Count Error",
					MessageBoxButton.OK);
				return -1;
			}
		}

		/*
        * FUNCTION	    : RefillBin
        * DESCRIPTION	: Updates the bin referenced by the restock request.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 int refillAmount          : The amount of parts used to refill the bin
        *                 
        * RETURNS		: NONE
        */
		public async Task RefillBin(int binID, int initialBinAmount, int refillAmount)
		{
			int newAmount = initialBinAmount + refillAmount;

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					using (SqlCommand cmd = new SqlCommand("sp_RefillBin", conn))
					{
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("@NewAmount", newAmount);
						cmd.Parameters.AddWithValue("@LastRestock", DateTime.UtcNow);
						cmd.Parameters.AddWithValue("@BinID", binID);

						int rowsAffected = await cmd.ExecuteNonQueryAsync();

						if (rowsAffected != 1)
						{
							MessageBox.Show($"Failed to refill Bin ID '{binID}'.",
								"Refill Error",
								MessageBoxButton.OK);

							return;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to refill Bin ID '{binID}': {ex}",
					"Refill Error",
					MessageBoxButton.OK);

				return;
			}
		}


		/*
        * FUNCTION	    : FinishRestockRequest
        * DESCRIPTION	: Updates the restock request to indicate that the request was fulfilled.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 string status             : Status of the restock request
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 int refillAmount          : The amount of parts used to refill the bin
        *                 DateTime completedAt      : The timestamp of which the request was fulfilled
        *                 
        * RETURNS		: NONE
        */
		public async Task FinishRestockRequest(int restockRequestID, string status, int initialBinAmount, int refillAmount, DateTime completedAt)
		{
			int newAmount = initialBinAmount + refillAmount;

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					using (SqlCommand cmd = new SqlCommand("sp_FinishRestockRequest", conn))
					{
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("@RefilledAt", completedAt);
						cmd.Parameters.AddWithValue("@Status", status);
						cmd.Parameters.AddWithValue("@RefillAmount", refillAmount);
						cmd.Parameters.AddWithValue("@NewAmount", newAmount);
						cmd.Parameters.AddWithValue("@CompletedAt", completedAt);
						cmd.Parameters.AddWithValue("@RequestID", restockRequestID);

						int rowsAffected = await cmd.ExecuteNonQueryAsync();

						if (rowsAffected != 1)
						{
							MessageBox.Show("More than 1 rows affected by restock request operation.",
								"Restock Request Error",
								MessageBoxButton.OK);

							return;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to update restock request record: {ex}",
					"Restock Request Error",
					MessageBoxButton.OK);

				return;
			}
		}
	}
}
