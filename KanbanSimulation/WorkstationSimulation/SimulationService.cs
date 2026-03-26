using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSimulation
{
    internal class SimulationService
    {
        private Config config;
        private Data data;

        public SimulationService(Config config, Data data)
        {
            this.config = config;
            this.data = data;
        }

        public void SimulateLampAssembly(string connectionString, int workstationID)
        {
            int workerAssemblyTime = GetAssemblyTime(connectionString, workstationID);
        }

        private int GetAssemblyTime(string connectionString, int workstationID)
        {
            int assemblyTimeBaseline = config.GetConfigurationInt(connectionString, "AssemblyTimeBaseline");

            string employeeExperienceLevel = data.GetWorkerExperience(connectionString, workstationID);

            decimal multiplier = GetTimeMultiplier(connectionString, employeeExperienceLevel);

            int finalAssemblyTime = CalculateAssemblyTime(assemblyTimeBaseline, multiplier);

            return finalAssemblyTime;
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
