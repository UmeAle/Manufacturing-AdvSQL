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
        private static Data data;
        private static SimulationService simulation;

        static void Main(string[] args)
        {
            config = new Config();
            data = new Data();
            input = new Input();

            connectionString = config.GetConnstring();
            int workstationID = input.ChooseWorkstationID();
            int orderAmount = input.GetOrderAmount();
            int assemblyTime = config.GetConfigurationInt(connectionString, "AssemblyTimeBaseLine");

            Console.WriteLine("Workstation Simulation Started\n");

            simulation = new SimulationService(config, data);

            simulation.SimulateLampAssembly(connectionString, workstationID, orderAmount);
        }
    }
}



