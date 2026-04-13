using Microsoft.Data.SqlClient;
using RunnerDisplay.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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


				// SQL QUERY
				// Retrieves bins that are below required inventory levels.
				// vw_LowBins view already filters bins considered low stock.
				// JOIN used to get readable workstation code.
				string query = @"SELECT w.StationCode, lb.PartName, lb.CurrentCount
                                 FROM vw_LowBins lb  
                                 JOIN Workstation w
                                 ON lb.WorkstationID = w.WorkstationID
                                 ORDER BY w.StationCode";

				SqlCommand cmd = new SqlCommand(query, conn);

				//Execute query and read results row by row
				using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						// Each object represents one alert on the Andon display
						queriedAlerts.Add(new AlertItem
						{
							WorkstationCode = reader["StationCode"].ToString(),

							//Name of part that is running low
							PartName = reader["PartName"].ToString(),

							// Current quantity remaining in bin
							CurrentCount = (int)reader["CurrentCount"],
						});
					}
				}
			}

			return queriedAlerts;
		}
	}
}
