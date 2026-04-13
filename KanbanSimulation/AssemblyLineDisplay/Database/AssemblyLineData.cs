using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AssemblyLineDisplay.Database
{
    public class AssemblyLineData
    {
        private string connectionString;

        public AssemblyLineData(string connectionString)
        {
            this.connectionString = connectionString;
        }

		public async Task<int> GetOrderQuantityConfig()
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
						SELECT ConfigurationValue 
						FROM Configuration 
						WHERE ConfigurationKey = 'OrderQuantity'";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						object? result = await cmd.ExecuteScalarAsync();

						if (result == null || result == DBNull.Value)
						{
							throw new Exception("OrderQuantity was not found in Configuration.");
						}

						if (!int.TryParse(result.ToString(), out int orderQty))
						{
							throw new Exception("OrderQuantity is not a valid integer.");
						}

						if (orderQty < 0)
						{
							throw new Exception("OrderQuantity cannot be negative.");
						}

						return orderQty;
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get order quantity from configuration table.", ex);
			}
		}

		public async Task<int> GetInProgressLampCount()
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
						SELECT COUNT(*)
						FROM LampAssembly
						WHERE Status = 'in_progress';";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						return Convert.ToInt32(await cmd.ExecuteScalarAsync());
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get quantity of lamps in progress.", ex);
			}
		}

		public async Task<int> GetRunningStationsCount()
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
                        SELECT COUNT(DISTINCT WorkstationID)
                        FROM LampAssembly
                        WHERE Status = 'in_progress';";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						return Convert.ToInt32(await cmd.ExecuteScalarAsync());
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Failed to get running stations count.", ex);
			}
		}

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

		public async Task<int> GetLampCountByStatus(string status)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
                        SELECT COUNT(*)
                        FROM LampAssembly
                        WHERE Status = @Status;";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Status", status);

						return Convert.ToInt32(await cmd.ExecuteScalarAsync());
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get lamp count for status '{status}'.", ex);
			}
		}

		public Task<int> GetCompletedLampsSuccessQuantity()
		{
			return GetLampCountByStatus("completed_pass");
		}

		public Task<int> GetDefectLampsFailQuantity()
		{
			return GetLampCountByStatus("completed_fail");
		}
	}
}
