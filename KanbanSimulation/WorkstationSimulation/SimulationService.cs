/*
 * FILE			         : SimulationService.cs
 * PROJECT		         : KanbanSimulation - WorkstationSimulation
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-24
 * DESCRIPTION	         : Contains the methods related to simulating the assembly
 *                         of a lamp assembly.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class SimulationService
    {
        private Config config;
        private Data data;
        private Input input;

        private const int MILLISECONDS_PER_SECOND = 1000;
        private const int BASE_SUCCESS_RATE = 100;
        private const int FIVE_MINUTES_IN_MILLISECONDS = 300000;

        public SimulationService(Config config, Data data)
        {
            this.config = config;
            this.data = data;
        }

        /*
        * FUNCTION	    : SimulateLampAssembly
        * DESCRIPTION	: Simulates a workstation completing a lamp order. 
        *                 Uses parts from bins, inserts a lamp record
        *                 and checks if bin quantity is low.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 int orderAmount           : Amount of lamps to be assembled
        *                 
        * RETURNS		: NONE
        */
        public void SimulateLampAssembly(string connectionString, int workstationID, int orderAmount)
        {
            string employeeExperienceLevel = data.GetWorkerExperience(connectionString, workstationID);

            int workerAssemblyTime = GetAssemblyTime(connectionString, workstationID, employeeExperienceLevel);

            int lampsAssembled = 0;

            while (lampsAssembled < orderAmount)
            {
                Console.WriteLine($"Workstation {workstationID} assembling lamp for {workerAssemblyTime} seconds...");

                //Comment out to allow prompt for refill to skip after 5 minutes or not
                Thread.Sleep(workerAssemblyTime * MILLISECONDS_PER_SECOND);


                data.UpdateParts(connectionString, workstationID);
                CreateLamp(connectionString, workstationID, workerAssemblyTime, employeeExperienceLevel);
                lampsAssembled++;

                List<int> lowBins = data.GetLowBinIDs(connectionString, workstationID);

                if (lowBins.Count > 0)
                {
                    HandleRestockRequests(connectionString, workstationID, lowBins);
                    lowBins.Clear();
                    continue;
                }
            }

            Console.WriteLine($"\n\nOrder completed. Lamps assembled: {lampsAssembled}\n");
        }

        /*
        * FUNCTION	    : HandleRestockRequests
        * DESCRIPTION	: Takes care of restock requests when a low
        *                 threshold alert is triggered.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 List<int> lowBins         : List of bins with low amount of parts
        *                 
        * RETURNS		: NONE
        */
        private void HandleRestockRequests(string connectionString, int workstationID, List<int> lowBins)
        {

            List<int> uncompletedRequestIDs = CreateRestockRequestForLowThresholdBins(connectionString, lowBins);

            while (true)
            {
                Console.Write("\n\nA 5-minute timer is about to trigger for the refill cycle with the associated runner. Do you want to skip the refill period? (Y/N): ");
                ConsoleKeyInfo keyinfo = Console.ReadKey();
                string key = keyinfo.Key.ToString();

                if (key.ToUpper() == "Y")
                {
                    Console.WriteLine("\n\nSkipping 5-minute refill period.\n");
                    RefillBinAndFinishRequest(connectionString, uncompletedRequestIDs);
                    break;
                }
                else if (key.ToUpper() == "N")
                {
                    Console.WriteLine("\n\nTriggering 5-minute refill period.\n");
                    Thread.Sleep(FIVE_MINUTES_IN_MILLISECONDS);
                    RefillBinAndFinishRequest(connectionString, uncompletedRequestIDs);
                    break;
                }
                else
                {
                    Console.WriteLine("\n\nPlease select Y or N to make a valid choice.\n");
                }
            }
        }

        /*
        * FUNCTION	    : CreateRestockRequestForLowThresholdBins
        * DESCRIPTION	: Sets up the restock request record to be logged
        *                 inside the database.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 List<int> lowBins         : List of bins with low amount of parts
        *                 
        * RETURNS		: NONE
        */
        private List<int> CreateRestockRequestForLowThresholdBins(string connectionString, List<int> lowBins)
        {
            List<int> restockRequestIDs = new List<int>();

            foreach (int binID in lowBins)
            {
                int runnerID = data.GetRunnerID(connectionString);
                int initialAmount = data.GetCurrentBinAmount(connectionString, binID);

                int requestRestockID = data.CreateNewRestockRequest(connectionString, runnerID, binID, "processing", initialAmount, DateTime.UtcNow);

                restockRequestIDs.Add(requestRestockID);
            }

            return restockRequestIDs;
        }

        /*
        * FUNCTION	    : RefillBinAndFinishRequest
        * DESCRIPTION	: Sets up the post-refill restock request record.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 List<int> lowBins         : List of bins with low amount of parts
        *                 
        * RETURNS		: NONE
        */
        private void RefillBinAndFinishRequest(string connectionString, List<int> processingRequestIDs)
        {
            foreach (int restockRequestID in processingRequestIDs)
            {
                int binID = data.GetBinIDFromRestockRequest(connectionString, restockRequestID);
                int initialAmount = data.GetCurrentBinAmount(connectionString, binID);
                int refillAmount = data.GetRefillAmount(connectionString, binID);

                data.RefillBin(connectionString, binID, initialAmount, refillAmount);
                data.FinishRestockRequest(connectionString, restockRequestID, "completed", initialAmount, refillAmount, DateTime.UtcNow);
            }
        }

        /*
        * FUNCTION	    : GetAssemblyTime
        * DESCRIPTION	: Gets the assembly time of each lamp with
        *                 employee experience level taken into account.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 string experienceLevel    : Employee experience level
        *                 
        * RETURNS		: finalAssemblyTime         : The final assembly time with experience level factored in
        */
        private int GetAssemblyTime(string connectionString, int workstationID, string experienceLevel)
        {
            int assemblyTimeBaseline = config.GetConfigurationInt(connectionString, "AssemblyTimeBaseline");


            decimal multiplier = GetTimeMultiplier(connectionString, experienceLevel);

            int finalAssemblyTime = CalculateAssemblyTime(assemblyTimeBaseline, multiplier);

            return finalAssemblyTime;
        }

        /*
        * FUNCTION	    : CreateLamp
        * DESCRIPTION	: Simulates the creation of a single lamp assembly.
        *                 The assembly time is shown afterwards.
        * PARAMETERS	: string connectionString   : Used to connect to DB
        *                 int workstationID         : Workstation identifier
        *                 int assemblyTime          : Total assembly time for the lamp assembly
        *                 string experienceLevel    : Employee experience level
        *    
        * RETURNS		: NONE
        */
        private void CreateLamp(string connectionString, int workstationID, int assemblyTime, string experienceLevel)
        {
            string lampStatus = CreateLampStatus(experienceLevel);
            int employeeID = data.GetEmployeeIDFromWorkstation(connectionString, workstationID);

            bool newLamp = data.InsertNewLamp(connectionString, employeeID, workstationID, lampStatus, assemblyTime);

            if (!newLamp)
            {
                throw new Exception("Failed to insert new lamp.");
            }

            Console.WriteLine($"New lamp assembled and record inserted. | Assembly Time: {assemblyTime}");
        }

        /*
        * FUNCTION	    : CreateLampStatus
        * DESCRIPTION	: Checks the outcome of the created lamp is with
        *                 employee experience level factored in for defect rates.
        * PARAMTERS     : string experienceLevel    : Employee experience level
        * 
        * RETURNS		: A string based on if the assembly was a success or failure
        */
        private string CreateLampStatus(string experienceLevel)
        {
            Random random = new Random();

            decimal failRate = GetFailureRate(experienceLevel);
            decimal successRoll = (decimal)random.NextDouble();

            if (successRoll < failRate)
            {
                return "completed_fail";
            }

            return "completed_pass";
        }

        /*
        * FUNCTION	    : GetFailureRate
        * DESCRIPTION	: Gets the defect rate of each employee experience level
        * PARAMTERS     : string experienceLevel    : Employee experience level
        * 
        * RETURNS		: decimal defectRate        : The defect rate of the final product
        */
        private decimal GetFailureRate(string experienceLevel)
        {
            decimal defectRate;

            switch (experienceLevel)
            {
                case "new":
                    defectRate = 0.0085M;
                    break;

                case "experienced":
                    defectRate = 0.0050M;
                    break;

                case "super":
                    defectRate = 0.0015M;
                    break;

                default:
                    throw new Exception("No employee experience detected.");
            }

            return defectRate;
        }

        /*
        * FUNCTION	    : GetTimeMultiplier
        * DESCRIPTION	: Gets the time multiplier of each experience level of an employee
        * PARAMTERS     : string connectionString   : The string used to connect to DB
        *                 string experienceLevel    : Employee experience level
        * 
        * RETURNS		: decimal multiplier        : The time multiplier based on employee experience level
        */
        private decimal GetTimeMultiplier(string connectionString, string experienceLevel)
        {
            string configKey;

            switch (experienceLevel)
            {
                case "new":
                    configKey = "NewMultiplier";
                    break;

                case "experienced":
                    configKey = "ExperiencedMultiplier";
                    break;

                case "super":
                    configKey = "SuperMultiplier";
                    break;

                default:
                    throw new Exception("No employee experience detected.");
            }

            decimal multiplier = config.GetConfigurationDecimal(connectionString, configKey);

            return multiplier;
        }

        /*
        * FUNCTION	    : CalculateAssemblyTime
        * DESCRIPTION	: Handles assembly time calculation with time multiplier.
        * PARAMETERS	: int assemblyTime          : The base assembly time without any multipliers
        *                 decimal multiplier        : The time multiplier based on employee experience level
        * 
        * RETURNS		: an int that contains the total assembly time after multiplying the multiplier to the baseline
        */
        private int CalculateAssemblyTime(int assemblyTime, decimal multiplier)
        {
            return (int)Math.Round(assemblyTime * multiplier);
        }
    }
}
