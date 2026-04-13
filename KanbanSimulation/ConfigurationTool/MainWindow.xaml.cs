/*
 * FILE			         : MainWindow.xaml.cs
 * PROJECT		         : KanbanSimulation - Configuration Tool
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to contain the main user interface
 *                         logic for the Configuration Tool. The program loads configuration values
 *                         from the database and displays them in a DataGrid where users can view and
 *                         edit system settings.
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ConfigurationTool.Services;
using ConfigurationTool.Model;
using ConfigurationTool.Configuration;

namespace ConfigurationTool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string connectionString;
        private readonly Config config;
        private readonly ConfigurationService service;

        public MainWindow()
        {
            InitializeComponent();
            config = new Config();

			string conn = config.GetConnstring();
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

            service = new ConfigurationService(connectionString);

			_ = LoadConfiguration();
        }

        /*
        * FUNCTION	    : LoadConfiguration
        * DESCRIPTION	: Retrieves configuration settings from the database and
        *                 displays them inside the DataGrid on the user interface.
        * PARAMETERS	: NONE
        * RETURNS		: NONE
        */
        private async Task LoadConfiguration()
        {
            try
            {
                ConfigGrid.ItemsSource = await service.GetConfiguration();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ERROR: {ex.Message}",
                    "Configuration Error",
                    MessageBoxButton.OK);
                Close();
            }

            //Temporary fake data for testing
            //ConfigGrid.ItemsSource = new List<ConfigurationItem>
            //{
            //    new ConfigurationItem
            //    {
            //        ConfigKey="HarnessCapacity",
            //        ConfigValue="55",
            //        Description="Harness bin capacity"
            //    },
            //    new ConfigurationItem
            //    {
            //        ConfigKey="ReflectorCapacity",
            //        ConfigValue="35",
            //        Description="Reflector bin capacity"
            //    },
            //    new ConfigurationItem
            //    {
            //        ConfigKey="SimulationSpeed",
            //        ConfigValue="1",
            //        Description="Simulation speed"
            //    }
            //};
        }

		/*
        * FUNCTION	    : SaveButton_Click
        * DESCRIPTION	: Handles the save changes button click event. Will update 
        *                 the configuration values stored in the database.
        * PARAMETERS	: object sender - UI control that triggered the event
        *                 Event data
        * RETURNS		: NONE
        */
		private async void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				List<ConfigurationItem> items = ConfigGrid.ItemsSource as List<ConfigurationItem>;

				if (items == null)
				{
					MessageBox.Show("No configuration data to save.");
					return;
				}

				await service.SaveConfiguration(items);

				MessageBox.Show("Configuration updated successfully.");
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					$"ERROR: {ex.Message}",
					"Save Error",
					MessageBoxButton.OK);
			}
		}
	}
}
