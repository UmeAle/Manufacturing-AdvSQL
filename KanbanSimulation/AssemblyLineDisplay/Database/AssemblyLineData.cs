using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AssemblyLineDisplay.Database
{
    class AssemblyLineData
    {
        private string connectionString;

        public AssemblyLineData(string connectionString)
        {
            this.connectionString = connectionString;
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

		public async Task<int> GetTotalLampCount(string status)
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
