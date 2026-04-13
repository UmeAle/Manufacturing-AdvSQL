/*
 * FILE			         : Data.cs
 * PROJECT		         : KanbanSimulation - WorkstationAndonDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to retrieve workstation inventory data
 *                         for the Andon Display.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;
using WorkstationAndonDisplay.Model;

namespace WorkstationAndonDisplay.Database
{
    internal class Data
    {
        private string connectionString;

        /*
         * FUNCTION    : Data (Constructor)
         * DESCRIPTION : Intializes database access with connection string.
         */
        public Data(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /*
        * FUNCTION    : GetAndonData
        * DESCRIPTION : Retrieves part inventory data for a specific
        *               workstation using vw_AndonDisplay view.
        */
        public async Task<List<AndonData>> GetAndonData(string workstationCode)
        {
            List<AndonData> rows = new List<AndonData>();

            //SQL Query retrives inventory and low-level indicators
            string query = @"
                SELECT WorkstationID, StationCode, PartID, PartName,
                       CurrentCount, MaxCapacity, LowThreshold, IsLow
                FROM vw_AndonDisplay
                WHERE StationCode = @StationCode
                ORDER BY PartID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    //Parameter prevents SQL injection
                    cmd.Parameters.AddWithValue("@StationCode", workstationCode);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        //Convert database rows into AndonData objects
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

        /*
        * FUNCTION    : GetWorkstationCodes
        * DESCRIPTION : Retrieve all workstation codes for 
        *               selectio in the UI
        */
        public async Task<List<string>> GetWorkstationCodes()
        {
            List<string> workstationCodes = new List<string>();

            string query = @"
                    SELECT StationCode
                    FROM Workstation
                    ORDER BY StationCode;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            workstationCodes.Add(reader["StationCode"].ToString() ?? "");
                        }
                    }
                }
            }

            return workstationCodes;
        }
    }
}
