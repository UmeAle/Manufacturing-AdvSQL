/*
 * FILE			         : ConfigurationService.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-10
 * DESCRIPTION	         : The purpose of this class is to retrieve configuration settings
 *                         and Kanban dashboard data from the SQL database. It communicates with
 *                         the Configuration and LampAsse,bly tables and converts database 
 *                         results into model objects used by the UI.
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
        * FUNCTION	    : GetKanbanData
        * DESCRIPTION	: Retrieves real-time Kanban dashboard statistics from the 
        *                 LampAssembly and Configuration tables.
        * RETURNS		: KanbanData - object containing calculated kanban statistics used for display.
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

                //Stations Running (70 seconds is used to allow a 60 second cycle time plus after for UI refresh timing)
                string stationsQuery =
                    @"SELECT COUNT(DISTINCT WorkstationID) FROM LampAssembly
                      WHERE AssemblyCompletedAt > DATEADD(second, -70, GETDATE())"; 

                SqlCommand cmdStations = new SqlCommand(stationsQuery, conn);
                data.StationsRunning = (int)cmdStations.ExecuteScalar();

                //In Progress (recent lamps started but not finished)
                // (If lamp completed within the last 60 seconds, it is considered active)
                string progressQuery =
                    @"SELECT COUNT(*) FROM LampAssembly 
                      WHERE AssemblyCompletedAt > DATEADD(second, -60, GETDATE())"; 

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

            //Return complete Kanban data object 
            return data;
        }


    }
}



