/*
 * FILE			         : MainWindow.xaml.cs
 * PROJECT		         : KanbanSimulation - Assembly Line Display
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-04-09
 * DESCRIPTION	         : The purpose of this class is to .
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
using AssemblyLineDisplay.Services;
using AssemblyLineDisplay.Model;
using AssemblyLineDisplay.Configuration;
using System.Collections.Generic;
using AssemblyLineDisplay.Database;

namespace AssemblyLineDisplay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string connectionString;
        private readonly Config config;
        private readonly DispatcherTimer timer;
        private readonly KanbanService service;

        //Constants
        private const int REFRESH_RATE_SECONDS = 1;

        public MainWindow()
        {
            InitializeComponent();
            config = new Config();

            string? conn = config.GetConnstring();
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

            _ = LoadKanbanData();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            await LoadKanbanData();
        }

        private async Task LoadKanbanData()
        { 
            KanbanData data = await service.GetKanbanData();

            decimal yield = 0;

            if (data.Completed > 0)
            {
                yield = ((decimal)(data.Pass) / data.Completed) * 100;
            }
           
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