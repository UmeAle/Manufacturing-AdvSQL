/*
 * FILE             : AndonService.cs
 * PROJECT          : KanbanSimulation - Andon Display
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This service class retrieves Andon alert data from the SQL
 *                    database. It queries the vw_LowBins view and Workstation table
 *                    to identify bins that are running low on parts.
 *                    The results are converted into AndonItem objects used by the UI.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RunnerDisplay.Model;
using RunnerDisplay.Database;
using Microsoft.Data.SqlClient;


namespace RunnerDisplay.Services
{
    class RunnerService
    {
        private string connectionString;

        public RunnerService(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /*
         * FUNCTION     : GetAlerts
         * DESCRIPTION  : Retrieves a list of workstations that require parts
         *                replenishment. Data is collected from the vw_LowBins
         *                database view and joined with the Workstation table
         *                to obtain the station code.
         *                The returned list is used to populate the Andon display.
         * PARAMETERS   : NONE
         * RETURNS      : List<AndonItem> - A list of alert objects containing workstation name,
         *                part name, and current inventory count.
         */
        public List<AlertItem> GetAlerts()
        {
            List<AlertItem> alerts = new List<AlertItem>();

            using (SqlConnection conn = new SqlConnection(DatabaseConnection.ConnectionString))
            {
                conn.Open();

                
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
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Each object represents one alert on the Andon display
                        alerts.Add(new AlertItem
                        {
                            Workstation = reader["StationCode"].ToString(),

                            //Name of part that is running low
                            PartName = reader["PartName"].ToString(),

                            // Current quantity remaining in bin
                            CurrentCount = (int)reader["CurrentCount"],
                        });
                    }
                }
             }

            //Return completed list of alerts
            return alerts;
        }
    }
}
