/*
 * FILE			         : AssemblyLineData.cs
 * PROJECT		         : KanbanSimulation - AssemblyLineDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to retrieve the assembly line 
 *						   statistics from the database for display in the Kanban dashboard.
 */

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationTool.Database
{
    public class AssemblyLineData
    {
        private string connectionString;

        /*
		* FUNCTION	    : AssemblyLineData (Constructor)
		* DESCRIPTION	: Intializes database service with connection string.                
		* RETURNS		: string connString - The parsed connection string
		*/
        public AssemblyLineData(string connectionString)
        {
            this.connectionString = connectionString;
        }

       /*
       * FUNCTION	    : GetOrderQuantityConfig 
       * DESCRIPTION	: Retrieves OrderQuantity value from Configuration table.                
       * RETURNS		: int orderQty
       */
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

						//Validate value exists
						if (result == null || result == DBNull.Value)
						{
							throw new Exception("OrderQuantity was not found in Configuration.");
						}

						//Validate integer conversion
						if (!int.TryParse(result.ToString(), out int orderQty))
						{
							throw new Exception("OrderQuantity is not a valid integer.");
						}

						//Ensure value is not negative 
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

       /*
       * FUNCTION	    : GetInProgressLampCount
       * DESCRIPTION	: Counts lamps currently in progress.                
       * RETURNS		: int count
       */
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

       /*
       * FUNCTION	    : GetRunningStationsCount
       * DESCRIPTION	: Counts unique workstations currently running.                
       * RETURNS		: int count
       */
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

      /*
      * FUNCTION	: GetTotalLampCount
      * DESCRIPTION	: Counts all completed lamps (pass or fail).                
      * RETURNS		: int count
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
      * FUNCTION	: GetLampCountByStatus
      * DESCRIPTION	: Count lamps filtered by a specific status value.             
      * PARAMETERS  : string status - lamp status value to filter
      * RETURNS		: int count
      */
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


     /*
      * FUNCTION	: GetCompletedLampsSuccessQuantity
      * DESCRIPTION	: Counts successfully completed lamps.                
      * RETURNS		: int count
      */
        public Task<int> GetCompletedLampsSuccessQuantity()
		{
			return GetLampCountByStatus("completed_pass");
		}

      /*
      * FUNCTION	: GetCompletedLampsFailQuantity
      * DESCRIPTION	: Counts defective completed lamps.                
      * RETURNS		: int count
      */
        public Task<int> GetDefectLampsFailQuantity()
		{
			return GetLampCountByStatus("completed_fail");
		}
	}
}
