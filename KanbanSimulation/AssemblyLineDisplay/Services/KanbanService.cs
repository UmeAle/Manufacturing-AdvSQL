/*
 * FILE			         : ConfigurationService.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-10
 * DESCRIPTION	         : The purpose of this class is to retrieve configuration settings
 *                         and Kanban dashboard data from the SQL database. It communicates with
 *                         the Configuration and LampAsse,bly tables and converts database 
 *                         results into model objects used by the UI.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using AssemblyLineDisplay.Model;
using AssemblyLineDisplay.Database;
using System.Windows.Media.Animation;
using System.Security.Cryptography.X509Certificates;

namespace AssemblyLineDisplay.Services
{
    public class KanbanService
    {
        private readonly string connectionString;
        private AssemblyLineData data;

        public KanbanService(string connectionString)
        {
            this.connectionString = connectionString;
            data = new AssemblyLineData(connectionString);
        }

		/*
        * FUNCTION	    : SetKanbanData
        * DESCRIPTION	: Retrieves real-time Kanban dashboard statistics from the 
        *                 LampAssembly and Configuration tables.
        * RETURNS		: KanbanData - object containing calculated kanban statistics used for display.
        */
		public async Task<KanbanData> GetKanbanData()
        {
            KanbanData kanbanData = new KanbanData()
            {
                OrderQuantity = await data.GetOrderQuantityConfig(),
                Completed = await data.GetTotalLampCount(),
                Pass = await data.GetCompletedLampsSuccessQuantity(),
                Defects = await data.GetDefectLampsFailQuantity(),
                StationsRunning = await data.GetRunningStationsCount(),
                InProgress = await data.GetInProgressLampCount()
            };

            return kanbanData;
        }
    }
}



