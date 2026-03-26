/*
 * FILE			         : Data.cs
 * PROJECT		         : KanbanSimulation - WorkstationSimulation
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-24
 * DESCRIPTION	         : Contains the methods that talk to the database directly.
 */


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

        /*
        * FUNCTION	    : GetWorkerExperience
        * DESCRIPTION	: Gets the experience level of an employee from the database.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 
        * RETURNS		: string experienceLevel    : Employee experience level
        */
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

        /*
        * FUNCTION	    : GetCurrentBinAmount
        * DESCRIPTION	: Gets the amount of parts inside a workstation bin from the database.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 
        * RETURNS		: int currentPartCount      : The amount of parts inside a bin
        */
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

        /*
        * FUNCTION	    : GetRefillAmount
        * DESCRIPTION	: Gets the refill amount through the use of the starting capacity of a bin.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 
        * RETURNS		: int startingCapacity      : The starting amount of parts a bin has
        */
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

        /*
        * FUNCTION	    : GetRunnerID
        * DESCRIPTION	: Gets the ID of a runner employee from the Employee table.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 
        * RETURNS		: int runnerID              : The employee ID of the runner
        */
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

        /*
        * FUNCTION	    : GetBinIDFromRestockRequest
        * DESCRIPTION	: Gets the bin ID through the use of a restock request ID.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int restockRequestID      : Used to get the bin associated with request
        *                 
        * RETURNS		: int binID                 : The bin used in the restock
        */
        public int GetBinIDFromRestockRequest(string connectionString, int restockRequestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT BinID
                                     FROM RestockRequest
                                     WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", restockRequestID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception("Failed to retrieve Bin ID from Restock Request ID.");
                        }

                        if (!int.TryParse(result.ToString(), out int binID))
                        {
                            throw new Exception($"Bin ID value '{result}' of Restock Request ID '{restockRequestID}' is not an integer.");
                        }

                        return binID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve Bin ID for RequestID {restockRequestID}.", ex);
            }
        }

        /*
        * FUNCTION	    : CreateNewRestockRequest
        * DESCRIPTION	: Inserts a new restock request record into the database.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int runnerID              : Employee ID of the runner
        *                 int binID                 : Bin identifier
        *                 string status             : Status of the restock request
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 DateTime requestAt        : The timestamp of which the request was made
        *                 
        * RETURNS		: NONE
        */
        public int CreateNewRestockRequest(string connectionString, int runnerID, int binID, string status, int initialBinAmount, DateTime requestedAt)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO 
                                        RestockRequest (RunnerID, BinID, Status, InitialAmount, RequestedAt)
                                     OUTPUT INSERTED.RequestID
                                     VALUES
                                        (@RunnerID, @BinID, @Status, @InitialAmount, @RequestedAt)";

                    // Getting the output from an insert query found here: https://learn.microsoft.com/en-us/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver17

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RunnerID", runnerID);
                        cmd.Parameters.AddWithValue("@BinID", binID);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@InitialAmount", initialBinAmount);
                        cmd.Parameters.AddWithValue("@RequestedAt", requestedAt);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception("Failed to retrieve RequestID after insert.");
                        }

                        if (!int.TryParse(result.ToString(), out int restockRequestID))
                        {
                            throw new Exception($"Restock Request ID value '{result}' is not an integer.");
                        }

                        return restockRequestID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create new restock request record.", ex);
            }
        }

        /*
        * FUNCTION	    : RefillBin
        * DESCRIPTION	: Updates the bin referenced by the restock request.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 int refillAmount          : The amount of parts used to refill the bin
        *                 
        * RETURNS		: NONE
        */
        public void RefillBin(string connectionString, int binID, int initialBinAmount, int refillAmount)
        {
            int newAmount = initialBinAmount + refillAmount;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE Bin
                             SET CurrentCount = @NewAmount,
                                 LastRestock = @LastRestock
                             WHERE BinID = @BinID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewAmount", newAmount);
                        cmd.Parameters.AddWithValue("@LastRestock", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("@BinID", binID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            throw new Exception($"Failed to refill Bin ID '{binID}'.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to refill Bin ID '{binID}'.", ex);
            }
        }

        /*
        * FUNCTION	    : FinishRestockRequest
        * DESCRIPTION	: Updates the restock request to indicate that the request was fulfilled.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int binID                 : Bin identifier
        *                 string status             : Status of the restock request
        *                 int initialBinAmount      : The amount of parts inside the bin before refill
        *                 int refillAmount          : The amount of parts used to refill the bin
        *                 DateTime completedAt      : The timestamp of which the request was fulfilled
        *                 
        * RETURNS		: NONE
        */
        public void FinishRestockRequest(string connectionString, int restockRequestID, string status, int initialBinAmount, int refillAmount, DateTime completedAt)
        {
            int newAmount = initialBinAmount + refillAmount;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE RestockRequest 
                                     SET RefilledAt = @RefilledAt,
                                         Status = @Status,
                                         RefillAmount = @RefillAmount,
                                         NewAmount = @NewAmount,
                                         CompletedAt = @CompletedAt
                                     WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RefilledAt", completedAt);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@RefillAmount", refillAmount);
                        cmd.Parameters.AddWithValue("@NewAmount", newAmount);
                        cmd.Parameters.AddWithValue("@CompletedAt", completedAt);
                        cmd.Parameters.AddWithValue("@RequestID", restockRequestID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            throw new Exception("More than 1 rows affected by restock request operation.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update restock request record.", ex);
            }
        }

        /*
        * FUNCTION	    : GetEmployeeIDFromWorkstation
        * DESCRIPTION	: Gets the ID of employee assigned to the workstation.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 
        * RETURNS		: int employeeID            : The ID of employee assigned to the workstation
        */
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

        /*
        * FUNCTION	    : UpdateParts
        * DESCRIPTION	: Updates the part amount inside a bin.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 
        * RETURNS		: NONE
        */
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
                                          WHERE 
                                            WorkstationID = @WorkstationID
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

        /*
        * FUNCTION	    : GetLowBinIDs
        * DESCRIPTION	: Gets the IDs of the bins inside the list of bins that triggered the low threshold alert.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 
        * RETURNS		: List<int> lowBinIDs       : The IDs of bins with a low amount of parts
        */
        public List<int> GetLowBinIDs(string connectionString, int workstationID)
        {
            List<int> lowBinIDs = new List<int>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT BinID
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

        /*
        * FUNCTION	    : InsertNewLamp
        * DESCRIPTION	: Inserts the record of a newly assembled lamp.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int employeeID            : The ID of the employee who assembled the lamp
        *                 int workstationID         : Workstation identifier
        *                 string status             : The outcome of the lamp after the defect rate
        *                 int assemblyDuration      : The total time of assembly with the multiplier
        *                 
        * RETURNS		: A bool which indicates success if 1 row was changed on the database and fail if otherwise
        */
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
