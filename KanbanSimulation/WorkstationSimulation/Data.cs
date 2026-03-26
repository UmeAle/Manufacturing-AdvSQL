using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class Data
    {
        public string GetWorkerExperience(string connectionString, int workstationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT e.ExperienceLevel
                                     FROM Workstation w
                                     INNER JOIN Employee e
                                     ON w.AssignedEmployeeID = e.EmployeeID
                                     WHERE w.WorkstationID = @WorkstationID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"Workstation ID '{workstationID}' not found.");
                        }

                        string experienceLevel = result.ToString();

                        if (string.IsNullOrWhiteSpace(experienceLevel))
                        {
                            throw new Exception($"Experience for level for employee assigned to Workstation ID '{workstationID}' is not a valid string.");
                        }

                        return result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to get worker experience level.", ex);
            }
        }
    }
}
