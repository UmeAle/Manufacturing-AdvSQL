/*
 * FILE			         : Program.cs
 * PROJECT		         : KanbanSimulation - WorkstationSimulation
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-24
 * DESCRIPTION	         : Simulates a workstation assembling fog lamps. The program connects
 *                         to the AssemblyFactoryDatabases database and repeatedly simulates
 *                         lamp production by consuming parts from bins, inserting lamp records
 *                         and checking for low inventory levels.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Threading;
using System.Net;

namespace WorkstationSimulation
{
    internal class Program
    {
        //Connects to the same database as configuration tool
        public static string connectionString;
        private static Config config;
        private static Input input;

        //Constant Values
        private const int WORKSTATION_ID = 1;
        private const int ASSEMBLY_TIME_SECONDS = 1;
        private const int MILLISECONDS_PER_SECOND = 1000;

        static void Main(string[] args)
        {
            // int workStationID = WORKSTATION_ID;
            config = new Config();
            input = new Input();

            connectionString = config.GetConnstring();
            int workstationID = input.ChooseWorkstationID();
            int assemblyTime = config.GetConfigurationInt(connectionString, "AssemblyTimeBaseLine");

            Console.WriteLine("Workstation Simulation Started\n");

            //Loop simulating continuous production
            while (true)
            {
                SimulateLampAssembly(workstationID);
            }
        }

        /*
        * FUNCTION	    : SimulateLampAssembly
        * DESCRIPTION	: Simulates one complete lamp assembly cycle. 
        *                 Uses parts from bins, inserts a lamp record
        *                 and checks if inventory is low
        * PARAMETERS	: int workStationID
        * RETURNS		: NONE
        */
        static void SimulateLampAssembly(int workStationID)
        {
            int assemblyTime = GetAssemblyTime(workStationID);

            Console.WriteLine($"Workstation {workStationID} assembling lamp...");

            //Simulate Work Time (wait 60 seconds)
            Thread.Sleep(assemblyTime * MILLISECONDS_PER_SECOND);

            //Reuce parts from bins
            UseParts(workStationID);

            //Create lamp record in database
            InsertLamp(workStationID, assemblyTime);

            //Check if bins are below threshold
            CheckLowInventory(workStationID);

            Console.WriteLine("Lamp completed\n");
        }

        /*
         * FUNCTION	    : GetAssemblyTime
         * DESCRIPTION	: Return fixed assembly time for workstation simulation
         * PARAMETERS	: int workStationID
         * RETURNS		: int (seconds)
         */
        static int GetAssemblyTime(int workStationID)
        {
            //Each lamp takes 60 seconds
            return ASSEMBLY_TIME_SECONDS;
        }

        /*
        * FUNCTION	    : UseParts
        * DESCRIPTION	: Reduces part quantities in bin_inventory table 
        *                 after one lamp in assembled
        * PARAMETERS	: int workStationID
        * RETURNS		: NONE
        */
        static void UseParts(int workStationID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string query = @"UPDATE Bin
                                 SET CurrentCount = CurrentCount - 1
                                 WHERE WorkstationID = @id
                                 AND CurrentCount > 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                //Parameter prevents SQl injection
                cmd.Parameters.AddWithValue("@id", workStationID);

                cmd.ExecuteNonQuery();
            }
        }

        /*
        * FUNCTION	    : InsertLamp
        * DESCRIPTION	: Inserts a completed lamp record into the lamp table
        * PARAMETERS	: int workStationID and int time
        * RETURNS		: NONE
        */
        static void InsertLamp(int workStationID, int time)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string query = @"INSERT INTO LampAssembly
                                 (Status, AssemblingEmployeeID, WorkstationID, AssemblyDurationInSeconds, AssemblyStartedAt, AssemblyCompletedAt)
                                 VALUES ('completed_pass', 1, @ws, @time, GETDATE(), GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ws", workStationID);
                cmd.Parameters.AddWithValue("@time", time);

                cmd.ExecuteNonQuery();
            }

        }

        /*
        * FUNCTION	    : CheckLowInventory
        * DESCRIPTION	: Checks bin_inventory table for parts that are 
        *                 below the low_threshold value and prints warning
        * PARAMETERS	: int workStationID
        * RETURNS		: NONE
        */
        static void CheckLowInventory(int workStationID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string query = @"SELECT PartID, CurrentCount
                                 FROM Bin
                                 WHERE WorkstationID = @id
                                 AND CurrentCount <= LowThreshold";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", workStationID);
                
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"LOW PART: Part {reader["PartID"]} count = {reader["CurrentCount"]}");

                }
            }

        }


    }
}



