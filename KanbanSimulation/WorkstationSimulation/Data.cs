using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlClient;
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

        public int GetCurrentBinAmount(string connectionString, int binID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT CurrentCount 
                                     FROM Bin 
                                     WHERE BinID = @BinID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BinID", binID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"No current part count for Bin ID '{binID}'.");
                        }

                        if (!int.TryParse(result.ToString(), out int currentPartCount))
                        {
                            throw new Exception($"Bin ID current part count '{result}' is not an integer.");
                        }

                        return currentPartCount;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get current part count for Bin ID '{binID}'.", ex);
            }
        }

        public int GetRefillAmount(string connectionString, int binID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT p.StartingBinCapacity 
                                     FROM Bin b
                                     INNER JOIN Part p
                                        ON b.PartID = p.PartID
                                     WHERE BinID = @BinID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BinID", binID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"No starting bin capacity for Bin ID '{binID}'.");
                        }

                        if (!int.TryParse(result.ToString(), out int startingCapacity))
                        {
                            throw new Exception($"Bin ID starting capacity '{result}' is not an integer.");
                        }

                        return startingCapacity;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get refill amount for Bin ID '{binID}'.", ex);
            }
        } 

        public int GetRunnerID(string connectionString)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT TOP 1 EmployeeID 
                                     FROM Employee
                                     WHERE Role = 'runner'
                                     ORDER BY EmployeeID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"No runners found in the database.");
                        }

                        if (!int.TryParse(result.ToString(), out int runnerID))
                        {
                            throw new Exception($"Runner ID value '{result}' is not an integer.");
                        }

                        return runnerID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get runner from the database.", ex);
            }
        }

        public int GetMaxBinCapacity(string connectionString, int binID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT MaxCapacity 
                                     FROM Bin
                                     WHERE Bin = @BinID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BinID", binID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception($"No Bin found with Bin ID '{binID}'.");
                        }

                        if (!int.TryParse(result.ToString(), out int runnerID))
                        {
                            throw new Exception($"Bin ID '{binID}' max capacity value '{result}' is not an integer.");
                        }

                        return runnerID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to max capacity for Bin ID '{binID}'.", ex);
            }
        }

        public void CreateNewRestockRequest(string connectionString, int runnerID, int binID, string status, int initialBinAmount, int refillAmount, int maxBinCapacity, DateTime requestedAt)
        {
            DateTime refilledAt = DateTime.UtcNow;
            int newAmount = initialBinAmount + refillAmount;

            if (newAmount > maxBinCapacity)
            {
                newAmount = maxBinCapacity;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO 
                                        RestockRequest (RunnerID, BinID, Status, InitialAmount, RefillAmount, NewAmount, RefilledAt, RequestedAt)
                                     VALUES
                                        (@RunnerID, @BinID, @Status, @InitialAmount, @RefillAmount, @NewAmount, @RefilledAt, @RequestedAt)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RunnerID", runnerID);
                        cmd.Parameters.AddWithValue("@BinID", binID);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@InitialAmount", initialBinAmount);
                        cmd.Parameters.AddWithValue("@RefillAmount", refillAmount);
                        cmd.Parameters.AddWithValue("@NewAmount", newAmount);
                        cmd.Parameters.AddWithValue("@RefilledAt", refilledAt);
                        cmd.Parameters.AddWithValue("@RequestAt", requestedAt);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            throw new Exception("Restock request insert failed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create new restock request record.", ex);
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

        public List<int> GetLowBinIDs(string connectionString, int workstationID)
        {
            List<int> lowBinIDs = new List<int>();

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

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lowBinIDs.Add(reader.GetInt32(0));
                            }
                        }
                    }
                }
                
                return lowBinIDs;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to get low inventory bin IDs.", ex);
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
