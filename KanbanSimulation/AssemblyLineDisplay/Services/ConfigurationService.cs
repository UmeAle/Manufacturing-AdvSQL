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

    }
}



