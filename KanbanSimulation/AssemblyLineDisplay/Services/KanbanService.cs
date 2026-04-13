/*
 * FILE			         : KanbanService.cs
 * PROJECT		         : KanbanSimulation - AssemblyLineDisplay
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
using ConfigurationTool.Model;
using ConfigurationTool.Database;
using System.Windows.Media.Animation;
using System.Security.Cryptography.X509Certificates;

namespace ConfigurationTool.Services
{
    public class KanbanService
    {
        private readonly string connectionString;
        private AssemblyLineData data;

        /*
        * FUNCTION	    : KanbanService
        * DESCRIPTION	: Initializes service with database connection stirng.
        */
        public KanbanService(string connectionString)
        {
            this.connectionString = connectionString;

            //Initialize database access helper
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
            // Create Kanban data object and populate with database values
            KanbanData kanbanData = new KanbanData()
            {
                // Target production quantity
                OrderQuantity = await data.GetOrderQuantityConfig(),

                // Total Completed lamps (pass + fail)
                Completed = await data.GetTotalLampCount(),

                // Successfully completed lamps
                Pass = await data.GetCompletedLampsSuccessQuantity(),

                // Defective completed lamps
                Defects = await data.GetDefectLampsFailQuantity(),

                // Number of active workstations
                StationsRunning = await data.GetRunningStationsCount(),

                // Lamps currently being assembled
                InProgress = await data.GetInProgressLampCount()
            };

            return kanbanData;
        }
    }
}



