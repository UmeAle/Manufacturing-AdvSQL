/*
 * FILE			         : ConfigurationService.cs
 * PROJECT		         : KanbanSimulation - ConfigurationTool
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
using System.Data.SqlClient;
using ConfigurationTool.Model;
using ConfigurationTool.Database;
using System.Windows.Media.Animation;

namespace ConfigurationTool.Services
{
    public class ConfigurationService
    {
        private string connectionString;
        private ConfigDatabase data;

        public ConfigurationService(string connectionString)
        {
            this.connectionString = connectionString;
            data = new ConfigDatabase(connectionString);
        }

        /*
         * FUNCTION	    : GetConfiguration
         * DESCRIPTION	: Retrieves all configuration records from the Configuration
         *                table and converts them into a list of ConfigurationItem objects
         *                which can be displayed in the UI.
         * PARAMETERS	: NONE
         * RETURNS		: List<ConfigurationItem> - containing all configuration values from db.
         */
        public async Task<List<ConfigurationItem>> GetConfiguration()
        {
            //Create list to store configuration objects
            List<ConfigurationItem> configs = new List<ConfigurationItem>();

            configs = await data.GetConfiguration();

            //Return list of config values
            return configs;
        }

        /*
         * FUNCTION	    : SaveConfiguration
         * DESCRIPTION	: Retrieves all configuration settings from
         *                the database.
         * PARAMETERS	: NONE
         * RETURNS		: List<ConfigurationItem> - containing all configuration values from db.
         */
        public async Task SaveConfiguration(List<ConfigurationItem> items)
        {
            //Loop through each configuration item and update database
			foreach (ConfigurationItem item in items)
			{
				await data.UpdateConfiguration(item.ConfigurationKey, item.ConfigurationValue, item.Description);
			}
		}

    }
}



