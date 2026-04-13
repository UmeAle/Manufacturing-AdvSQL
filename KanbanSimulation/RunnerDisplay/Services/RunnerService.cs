/*
 * FILE             : RunnerService.cs
 * PROJECT          : KanbanSimulation - Runnerisplay
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This service class retrieves request data and processes
 *                    bin refills for the Runner display.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RunnerDisplay.Model;
using RunnerDisplay.Database;
using Microsoft.Data.SqlClient;


namespace RunnerDisplay.Services
{
    class RunnerService
    {
        private readonly AlertData data;
        private string connectionString;

        /*
         * FUNCTION     : RunnerService (Constructor)
         * DESCRIPTION  : Intializes service with database connection string.
         */
        public RunnerService(string connectionString)
        {
            this.connectionString = connectionString;
            data = new AlertData(connectionString);
        }

        /*
         * FUNCTION     : GetAlerts
         * DESCRIPTION  : Retrieves active restock requests from database.
         */
        public async Task<List<AlertItem>> GetAlerts()
        {
            List<AlertItem> alerts = new List<AlertItem>();

            alerts = await data.QueryAlerts();

            //Return completed list of alerts
            return alerts;
        }

        /*
        * FUNCTION     : Refill
        * DESCRIPTION  : Calculates refill quantity and updates bin
        *                and restock request status.
        */
        public async Task Refill(int binID, int requestID)
        {
            //Get target capacity for bin
            int targetCapacity = await data.GetTargetBinCapacity(binID);

            //Get current amount of parts in bin
            int currentBinAmount = await data.GetCurrentBinAmount(binID);

            //Calculate amount required to refill bin
            int refillAmount = targetCapacity - currentBinAmount;

            //Validate refill amount
            if (refillAmount < 0)
            {
                throw new Exception($"Calculated refill amount for Bin ID '{binID}' was negative.");
            }

            //Process refill using stored procedures
            await data.ProcessRefill(binID, requestID, currentBinAmount, refillAmount);
        }
    }
}
