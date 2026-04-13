/*
 * FILE             : AndonService.cs
 * PROJECT          : KanbanSimulation - Andon Display
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This service class retrieves Andon alert data from the SQL
 *                    database. It queries the vw_LowBins view and Workstation table
 *                    to identify bins that are running low on parts.
 *                    The results are converted into AndonItem objects used by the UI.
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

        public RunnerService(string connectionString)
        {
            this.connectionString = connectionString;
            data = new AlertData(connectionString);
        }

        /*
         * FUNCTION     : GetAlerts
         * DESCRIPTION  : Retrieves a list of workstations that require parts
         *                replenishment. Data is collected from the vw_LowBins
         *                database view and joined with the Workstation table
         *                to obtain the station code.
         *                The returned list is used to populate the Andon display.
         * PARAMETERS   : NONE
         * RETURNS      : List<AndonItem> - A list of alert objects containing workstation name,
         *                part name, and current inventory count.
         */
        public async Task<List<AlertItem>> GetAlerts()
        {
            List<AlertItem> alerts = new List<AlertItem>();

            alerts = await data.QueryAlerts();

            //Return completed list of alerts
            return alerts;
        }

        public async Task Refill(int binID, int requestID)
        {
            int targetCapacity = await data.GetTargetBinCapacity(binID);
            int currentBinAmount = await data.GetCurrentBinAmount(binID);

            int refillAmount = targetCapacity - currentBinAmount;

            if (refillAmount < 0)
            {
                throw new Exception($"Calculated refill amount for Bin ID '{binID}' was negative.");
            }

            await data.ProcessRefill(binID, requestID, currentBinAmount, refillAmount);
        }
    }
}
