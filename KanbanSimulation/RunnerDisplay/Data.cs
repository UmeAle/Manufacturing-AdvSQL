using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace WorkstationAndonDisplay
{
    internal class Data
    {
        private string connectionString;

        public Data(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<List<AndonData>> GetAndonData(int workstationId)
        {
            List<AndonData> rows = new List<AndonData>();

            string query = @"
                SELECT WorkstationID, StationCode, PartID, PartName,
                       CurrentCount, MaxCapacity, LowThreshold, IsLow
                FROM vw_AndonDisplay
                WHERE WorkstationID = @WorkstationID
                ORDER BY PartID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@WorkstationID", workstationId);

                    conn.Open();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            AndonData part = new AndonData();
                            part.WorkstationID = Convert.ToInt32(reader["WorkstationID"]);
                            part.StationCode = reader["StationCode"].ToString() ?? "";
                            part.PartID = Convert.ToInt32(reader["PartID"]);
                            part.PartName = reader["PartName"].ToString() ?? "";
                            part.CurrentCount = Convert.ToInt32(reader["CurrentCount"]);
                            part.MaxCapacity = Convert.ToInt32(reader["MaxCapacity"]);
                            part.LowThreshold = Convert.ToInt32(reader["LowThreshold"]);
                            part.IsLow = Convert.ToInt32(reader["IsLow"]) == 1;

                            rows.Add(part);
                        }
                    }
                }
            }

            return rows;
        }
    }
}
