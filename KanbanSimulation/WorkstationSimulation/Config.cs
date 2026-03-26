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
        public string GetConnstring()
        {
            string connString = ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString;

            if (string.IsNullOrEmpty(connString))
            {
                return null;
            }

            return connString;
        }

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

                        if (!decimal.TryParse(result.ToString(), out decimal assemblyTime))
                        {
                            throw new Exception($"Configuration value '{configKey}' is not a valid integer");
                        }

                        return assemblyTime;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve assembly time from Configuration table.", ex);
            }
        }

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
                                    WHERE ConfigurationKey = @configKey";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@configKey", configKey);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"Configuration key '{configKey}' was not found.");
                        }

                        if (!int.TryParse(result.ToString(), out int assemblyTime))
                        {
                            throw new Exception($"Configuration value '{configKey}' is not a valid integer");
                        }

                        return assemblyTime;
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
