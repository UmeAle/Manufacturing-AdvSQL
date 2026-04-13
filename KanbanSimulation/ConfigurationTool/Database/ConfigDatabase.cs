/*
 * FILE			         : ConfigDatabase.cs
 * PROJECT		         : KanbanSimulation - ConfigurationTool
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to retrieve and update
 *						   configurations settings stored in the database.
 */

using ConfigurationTool.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationTool.Database
{
	internal class ConfigDatabase
	{
		private string connectionString;

        /*
         * FUNCTION	    : ConfigDatabase
         * DESCRIPTION	: Handles database operations related to
         *				  configuration settings
         */
        public ConfigDatabase(string connectionString)
		{
			this.connectionString = connectionString;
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

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
					SELECT ConfigurationKey, 
						   ConfigurationValue, 
						   Description 
					FROM Configuration";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{

						//Execite query and read results
						using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
						{

							while (await reader.ReadAsync())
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
			catch (Exception ex)
			{
				throw new Exception("Failed to retrieve configuration settings.", ex);
			}
		}

		/*
         * FUNCTION	    : UpdateConfiguration
         * DESCRIPTION	: Updates the values of configuration settings in the database.
         * PARAMETERS	: string key			: Configuration setting name
         *				  string value			: Configuration setting value
         *				  string description	: Description of configuration setting
         * RETURNS		: NONE
         */
		public async Task UpdateConfiguration(string key, string value, string description)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					await conn.OpenAsync();

					string query = @"
				UPDATE Configuration
				SET ConfigurationValue = @ConfigurationValue,
					Description = @Description
				WHERE ConfigurationKey = @ConfigurationKey;";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@ConfigurationValue", value);
						cmd.Parameters.AddWithValue("@Description", description);
						cmd.Parameters.AddWithValue("@ConfigurationKey", key);

						int rowsAffected = await cmd.ExecuteNonQueryAsync();

						if (rowsAffected != 1)
						{
							throw new Exception($"Failed to update configuration key '{key}'.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to update configuration for key '{key}'.", ex);
			}
		}
	}
}
