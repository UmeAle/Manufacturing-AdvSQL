/*
 * FILE			         : ConfigurationService.cs
 * PROJECT		         : KanbanSimulation - Configuration Tool
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to contain the service responsible
 *                         for retrieving and updating configuration data from the SQL database.
 *                         The service communicates with the Configuration table and converts 
 *                         database rows into ConfigurationItem object used by the application.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using AssemblyLineDisplay.Model;
using AssemblyLineDisplay.Database;
using System.Windows.Media.Animation;
using System.Security.Cryptography.X509Certificates;

namespace AssemblyLineDisplay.Services
{
    public class ConfigurationService
    {
        /*
         * FUNCTION	    : GetConfiguration
         * DESCRIPTION	: Retrieves all configuration records from the Configuration
         *                table and converts them into a list of ConfigurationItem objects
         *                which can be displayed in the UI.
         * PARAMETERS	: NONE
         * RETURNS		: List<ConfigurationItem> - containing all configuration values from db.
         */
        public List<ConfigurationItem> GetConfiguration()
        {
            //Create list to store configuration objects
            List<ConfigurationItem> configs = new List<ConfigurationItem>();

            using (SqlConnection conn = new SqlConnection(DatabaseConnection.ConnectionString))
            {
                conn.Open();

                string query = "SELECT ConfigurationKey, ConfigurationValue, Description FROM Configuration";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    //Execite query and read results
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            //Create new configuration item from database row
                            configs.Add(new ConfigurationItem
                            {
                                ConfigurationKey = reader["ConfigurationKey"].ToString(),
                                ConfigurationValue = reader["ConfigurationValue"].ToString(),
                                Description = reader["Description"].ToString()
                            });
                        }
                    }
                }
            }
            //Return list of config values
            return configs;
        }

        /*
        * FUNCTION	    : 
        * DESCRIPTION	: 
        * PARAMETERS	: NONE
        * RETURNS		: 
        */
        public KanbanData GetKanbanData()
        {
            KanbanData data = new KanbanData();

            using (SqlConnection conn = new SqlConnection(Database.DatabaseConnection.ConnectionString))
            {
                conn.Open();

                //Completed Lamps
                string completedQuery =
                    @"SELECT COUNT(*) FROM LampAssembly WHERE Status LIKE 'completed%'";

                SqlCommand cmdCompleted = new SqlCommand(completedQuery, conn);
                data.Completed = (int)cmdCompleted.ExecuteScalar();

                //Defects
                string defectQuery =
                    @"SELECT COUNT(*) FROM LampAssembly WHERE Status LIKE 'completed_fail'";

                SqlCommand cmdDefects = new SqlCommand(defectQuery, conn);
                data.Defects = (int)cmdDefects.ExecuteScalar();

                //Stations Running
                string stationsQuery =
                    @"SELECT COUNT(DISTINCT WorkstationID) FROM LampAssembly
                      WHERE AssemblyCompletedAt > DATEADD(second, -70, GETDATE())"; //assem is 60 so 10 sec buffer for refresh timing

                SqlCommand cmdStations = new SqlCommand(stationsQuery, conn);
                data.StationsRunning = (int)cmdStations.ExecuteScalar();

                //In Progress (recent lamps started but not finished)
                string progressQuery =
                    @"SELECT COUNT(*) FROM LampAssembly 
                      WHERE AssemblyCompletedAt > DATEADD(second, -60, GETDATE())"; //if lamp finishes in last 60 sec (assume its being worked on)

                SqlCommand cmdProgress = new SqlCommand(progressQuery, conn);
                data.InProgress = (int)cmdProgress.ExecuteScalar();

                //Order Quantity from Configuration Table
                string orderQuery =
                    @"SELECT ConfigurationValue FROM Configuration WHERE ConfigurationKey = 'OrderQuantity'";

                SqlCommand cmdOrder = new SqlCommand(orderQuery, conn);
                object result = cmdOrder.ExecuteScalar();

                if (result != null)
                {
                    data.OrderQty = int.Parse(result.ToString());
                }
            }

            return data;
        }


    }
}



