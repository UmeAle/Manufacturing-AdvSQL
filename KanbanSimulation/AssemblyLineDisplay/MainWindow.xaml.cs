/*
 * FILE			         : MainWindow.xaml.cs
 * PROJECT		         : KanbanSimulation - AssemblyLineDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-09
 * DESCRIPTION	         : The purpose of this class is to display real-time Kanban production
 *                         statistics retrieved from the database.
 */

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ConfigurationTool.Services;
using ConfigurationTool.Model;
using ConfigurationTool.Configuration;
using System.Collections.Generic;
using ConfigurationTool.Database;

namespace ConfigurationTool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Database connection string retrieved form cofig file
        private readonly string connectionString;
        
        //Configuration helper for reading App.config values
        private readonly Config config;

        //Timer used to auto-refresh Kanban data
        private readonly DispatcherTimer timer;

        //Service used to retrieve Kanban data from database
        private readonly KanbanService service;

        //Constants
        private const int REFRESH_RATE_SECONDS = 1;
        public MainWindow()
        {
            InitializeComponent();
            config = new Config();

            //Retrieve connectiong string from App.config
            string? conn = config.GetConnstring();

            //Validate conneciton string exists
			if (string.IsNullOrWhiteSpace(conn))
			{
				MessageBox.Show(
					"Please check connection string inside the configuration file.",
					"Connection String Error",
					MessageBoxButton.OK);
				Application.Current.Shutdown();
				return;
			}

            connectionString = conn;

            service = new KanbanService(connectionString);

			//Auto refresh every 1 second
			timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(REFRESH_RATE_SECONDS);
            timer.Tick += Timer_Tick;
            timer.Start();

            //Load data immedietly when application starts
            _ = LoadKanbanData();
        }

        /*
         * FUNCTION    : Timer_Tick
         * DESCRIPTION : Triggered each time timer interval elapses.
         *               Refreshes Kanban dashboard data.
         */
        private async void Timer_Tick(object sender, EventArgs e)
        {
            await LoadKanbanData();
        }

        /*
         * FUNCTION    : LoadKanbanData
         * DESCRIPTION : Retrieves latest Kanban statistics and updates UI text.
         */
        private async Task LoadKanbanData()
        { 
            //Retrieve dashboard values from service
            KanbanData data = await service.GetKanbanData();

            //Calculated yield
            decimal yield = 0;

            if (data.Completed > 0)
            {
                yield = ((decimal)(data.Pass) / data.Completed) * 100;
            }
           
            //Update UI text fields with latest values
            txtOrderQty.Text = "Order Quantity: " + data.OrderQuantity;
            txtCompleted.Text = "Total Lamps: " + data.Completed;
            txtDefects.Text = "Lamps with Defects: " + data.Defects;
            txtPass.Text = "Lamps with No Defects: " + data.Pass; 
            txtYield.Text = "Yield: " + yield.ToString("F1") + "%";
            txtStationsRunning.Text = "Stations Running: " + data.StationsRunning;
            txtInProgress.Text = "Currently In Progress: " + data.InProgress + " lamps";
        }

    }
}