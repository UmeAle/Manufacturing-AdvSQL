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
using System.Collections.Generic;
using AssemblyLineDisplay.Database;

namespace AssemblyLineDisplay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;

        //Constants
        int SECONDS = 2;

        public MainWindow()
        {
            InitializeComponent();

            //Auto refresh every 2 seconds
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(SECONDS);
            timer.Tick += Timer_Tick;
            timer.Start();

            LoadKanbanData();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            LoadKanbanData();
        }

        private void LoadKanbanData()
        {
            ConfigurationService service = new ConfigurationService();

            List<ConfigurationItem> configs = service.GetConfiguration();

            int orderQty = 0;
            int completed = 0;
            int defects = 0;
            int stationsRunning = 0;
            int inProgress = 0;

            foreach (ConfigurationItem item in configs)
            {
                switch (item.ConfigurationKey)
                {
                    case "OrderQuantity":
                        orderQty = int.Parse(item.ConfigurationValue);
                        break;

                    case "Completed":
                        completed = int.Parse(item.ConfigurationValue);
                        break;

                    case "Defects":
                        defects = int.Parse(item.ConfigurationValue);
                        break;

                    case "StationsRunning":
                        stationsRunning = int.Parse(item.ConfigurationValue);
                        break;

                    case "InProgress":
                        inProgress = int.Parse(item.ConfigurationValue);
                        break;
                }
            }

            decimal yield = 0;

            if (completed > 0)
            {
                yield = ((decimal)(completed - defects) / completed) * 100;
            }

            txtOrderQty.Text = "Order Quantity: " + orderQty;
            txtCompleted.Text = "Completed Lamps: " + completed;
            txtDefects.Text = "Defects: " + defects;
            txtYield.Text = "Yield: " + yield.ToString("F1") + "%";
            txtStationsRunning.Text = "Stations Running: " + stationsRunning;
            txtInProgress.Text = "Currently In Progress: " + inProgress + " lamps";
        }

    }
}