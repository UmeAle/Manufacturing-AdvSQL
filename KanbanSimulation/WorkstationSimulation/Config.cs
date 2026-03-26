/*
 * FILE			         : Config.cs
 * PROJECT		         : KanbanSimulation - WorkstationSimulation
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-24
 * DESCRIPTION	         : Contains the methods that parse configuration values from the database and configuration file.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace WorkstationSimulation
{
    internal class Config
    {
        /*
        * FUNCTION	    : GetConnstring
        * DESCRIPTION	: Gets the connection string from the configuration file.
        *                 
        * RETURNS		: string connString         : The parsed connection string
        */
        public string GetConnstring()
        {
            string connString = ConfigurationManager.ConnectionStrings["AssemblyDatabaseConnection"]?.ConnectionString;

            if (string.IsNullOrEmpty(connString))
            {
                return null;
            }

            return connString;
        }

        /*
        * FUNCTION	    : GetConfigurationDecimal
        * DESCRIPTION	: Gets a decimal value from a specified configuration key inside the configuration table.
        * PARAMETERS    : string connectionString   : String used to connect to DB
        *                 string configKey          : The specified key inside the configuration table*                 
        * RETURNS		: decimal configValue       : The decimal value of the config key
        */
        public decimal GetConfigurationDecimal(string connectionString, string configKey)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT 
                                        ConfigurationValue
                                    FROM Configuration
                                    WHERE ConfigurationKey = @configKey";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@configKey", configKey);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"Configuration key '{configKey}' was not found.");
                        }

                        if (!decimal.TryParse(result.ToString(), out decimal configValue))
                        {
                            throw new Exception($"Configuration value '{configKey}' is not a valid integer");
                        }

                        return configValue;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve assembly time from Configuration table.", ex);
            }
        }

        /*
        * FUNCTION	    : GetConfigurationInt
        * DESCRIPTION	: Gets an int value from a specified configuration key inside the configuration table.
        * PARAMETERS    : string connectionString   : String used to connect to DB
        *                 string configKey          : The specified key inside the configuration table
        *                 
        * RETURNS		: decimal configValue       : The int value of the config key
        */
        public int GetConfigurationInt(string connectionString, string configKey)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    string query = @"SELECT 
                                        ConfigurationValue
                                    FROM Configuration
                                    WHERE ConfigurationKey = @ConfigKey";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConfigKey", configKey);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"Configuration key '{configKey}' was not found.");
                        }

                        if (!int.TryParse(result.ToString(), out int configValue))
                        {
                            throw new Exception($"Configuration value '{configKey}' is not a valid integer");
                        }

                        return configValue;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve assembly time from Configuration table.", ex);
            }
        }
    }
}
