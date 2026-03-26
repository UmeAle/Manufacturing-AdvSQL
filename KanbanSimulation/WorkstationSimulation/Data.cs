using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class Data
    {
        private const int PRESET_BIN_AMOUNT = 6;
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
                            throw new Exception($"Workstation ID '{workstationID}' employee experience level not found.");
                        }

                        string experienceLevel = result.ToString();

                        if (string.IsNullOrWhiteSpace(experienceLevel))
                        {
                            throw new Exception($"Experience for level for employee assigned to Workstation ID '{workstationID}' is not a valid string.");
                        }

                        return experienceLevel;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to get worker experience level.", ex);
            }
        }

        public int GetEmployeeIDFromWorkstation(string connectionString, int workstationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT AssignedEmployeeID
                                     FROM Workstation
                                     WHERE WorkstationID = @WorkstationID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"No assigned employee found for workstation ID '{workstationID}'.");
                        }

                        if (!int.TryParse(result.ToString(), out int employeeID))
                        {
                            throw new Exception($"Workstation ID '{workstationID}' employee ID is not an integer.");
                        }

                        return employeeID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get Employee ID from Workstation ID '{workstationID}'.", ex);
            }
        }

        public void UpdateParts(string connectionString, int workstationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to check if the workstation has the right amount of parts bins
                    string binQuery = @"SELECT COUNT(*)
                                        FROM Bin
                                        WHERE WorkstationID = @WorkstationID
                                        AND CurrentCount > 0";

                    using (SqlCommand cmd = new SqlCommand(binQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);

                        int availableBins = (int)cmd.ExecuteScalar();

                        if (availableBins < 6)
                        {
                            throw new Exception($"Workstation ID '{workstationID}' does not have enough parts to assemble a lamp.");
                        }
                    }

                    // Query to update the workstation bins
                    string updateQuery = @"UPDATE Bin
                                          SET CurrentCount = CurrentCount - 1
                                          WHERE WorkstationID = @WorkstationID
                                          AND CurrentCount > 0";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != PRESET_BIN_AMOUNT)
                        {
                            throw new Exception($"Expected to update 6 bins for Workstation ID '{workstationID}'; Only {rowsAffected} rows updated.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating parts.", ex);
            }
        }

        public bool HasLowInventory(string connectionString, int workstationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT COUNT(*)
                                     FROM Bin
                                     WHERE WorkstationID = @WorkstationID
                                     AND CurrentCount <= LowThreshold";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to check low inventory.", ex);
            }
        }

        public bool InsertNewLamp(string connectionString, int employeeID, int workstationID, string status, int assemblyDuration)
        {
            DateTime completedAt = DateTime.UtcNow;
            DateTime startedAt = completedAt.AddSeconds(-assemblyDuration);
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO 
                                        LampAssembly (Status, AssemblingEmployeeID, WorkstationID, AssemblyDurationInSeconds, AssemblyStartedAt, AssemblyCompletedAt)
                                     VALUES
                                        (@Status, @EmployeeID, @WorkstationID, @AssemblyDuration, @StartedAt, @CompletedAt)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                        cmd.Parameters.AddWithValue("@WorkstationID", workstationID);
                        cmd.Parameters.AddWithValue("@AssemblyDuration", assemblyDuration);
                        cmd.Parameters.AddWithValue("@StartedAt", startedAt);
                        cmd.Parameters.AddWithValue("@CompletedAt", completedAt);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert new lamp assembly record.", ex);
            }
        }
    }
}
