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

        private const int MILLISECONDS_PER_SECOND = 1000;
        private const int BASE_SUCCESS_RATE = 100;

        public SimulationService(Config config, Data data)
        {
            this.config = config;
            this.data = data;
        }

        public void SimulateLampAssembly(string connectionString, int workstationID, int orderAmount)
        {
            string employeeExperienceLevel = data.GetWorkerExperience(connectionString, workstationID);

            int workerAssemblyTime = GetAssemblyTime(connectionString, workstationID, employeeExperienceLevel);

            int lampsAssembled = 0;

            while (lampsAssembled < orderAmount)
            {
                Console.WriteLine($"Workstation {workstationID} assembling lamp...");

                Thread.Sleep(workerAssemblyTime * MILLISECONDS_PER_SECOND);


                data.UpdateParts(connectionString, workstationID);
                CreateLamp(connectionString, workstationID, workerAssemblyTime, employeeExperienceLevel);
                List<int> lowBins = data.GetLowBinIDs(connectionString, workstationID);

                if (lowBins.Count > 0)
                {
                    CreateRestockRequestForLowThresholdBins(connectionString, workstationID, lowBins);
                    break;
                }
            }
        }

        private void CreateRestockRequestForLowThresholdBins(string connectionString, int workstationID, List<int> lowBins) 
        {
            foreach(int binID in lowBins)
            {
                int runnerID = data.GetRunnerID(connectionString);
                int initialAmount = data.GetCurrentBinAmount(connectionString, binID);
                int refillAmount = data.GetRefillAmount(connectionString, binID);
                int maxBinCapacity = data.GetMaxBinCapacity(connectionString, binID);

                data.CreateNewRestockRequest(connectionString, runnerID, binID, "processing", initialAmount, refillAmount, maxBinCapacity, DateTime.UtcNow);
            }
        }

        private int GetAssemblyTime(string connectionString, int workstationID, string experienceLevel)
        {
            int assemblyTimeBaseline = config.GetConfigurationInt(connectionString, "AssemblyTimeBaseline");


            decimal multiplier = GetTimeMultiplier(connectionString, experienceLevel);

            int finalAssemblyTime = CalculateAssemblyTime(assemblyTimeBaseline, multiplier);

            return finalAssemblyTime;
        }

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

        private string CreateLampStatus(string experienceLevel)
        {
            Random random = new Random();

            decimal successRate = GetFailureRate(experienceLevel);
            decimal successRoll = (decimal)random.NextDouble();

            if (successRoll < successRate)
            {
                return "completed_fail";
            }

            return "completed_pass";
        }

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

        private int CalculateAssemblyTime(int assemblyTime, decimal multiplier)
        {
            return (int)Math.Round(assemblyTime * multiplier);
        }
    }
}
