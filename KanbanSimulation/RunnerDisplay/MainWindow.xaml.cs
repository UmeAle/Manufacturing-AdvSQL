/*
 * FILE             : MainWindow.xaml.cs
 * PROJECT          : KanbanSimulation - RunnerDisplay
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This file displays active restock requests and allows
 *					  runners to refill bins.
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
using RunnerDisplay.Services;
using RunnerDisplay.Model;
using RunnerDisplay.Configuration;

namespace RunnerDisplay
{

	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private readonly string connectionString;
		private readonly Config config;
		private DispatcherTimer timer;
		private const int REFRESH_INTERVAL_SECONDS = 1;

		/*
       * FUNCTION     : MainWindow (Constructor)
       * DESCRIPTION  : Initializes UI, load connection string
       *				and starts auto-refresh timer.
       */
		public MainWindow()
		{
			InitializeComponent();

			config = new Config();

			//Retrive connection string
			string? conn = config.GetConnstring();

			//Validate connection string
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

			//Create Timer Object
			timer = new DispatcherTimer();

			//Set refresh interval to 1 second
			timer.Interval = TimeSpan.FromSeconds(REFRESH_INTERVAL_SECONDS);

			//Attach event handler that runs every time timer ticks
			timer.Tick += Timer_Tick;

			//Start automatic refresh timer
			timer.Start();

			//Load Alerts
			_ = LoadAlerts();
		}

		/*
         * FUNCTION     : Timer_Tick
         * DESCRIPTION  : Event handler that executes every 2 seconds.
         *                Calls LoadAlerts() to refresh alert list.
         */
		private async void Timer_Tick(object sender, EventArgs e)
		{
			await LoadAlerts();
		}

		/*
         * FUNCTION     : LoadAlerts
         * DESCRIPTION  : Retrieves  active restock requests and 
         *			      displays them in the UI.
         */
		private async Task LoadAlerts()
		{
			try
			{
				RunnerService service = new RunnerService(connectionString);

				//Retrieve list of active alerts from database
				List<AlertItem> alerts = await service.GetAlerts();

				//Clear existing items in UI list before refreshing 
				alertList.ItemsSource = alerts;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error loading alerts: {ex}",
					"Alert Loading Error",
					MessageBoxButton.OK);

				Application.Current.Shutdown();
				return;
			}
		}

        /*
         * FUNCTION     : btnRefill_Click
         * DESCRIPTION  : Refills selected bin and updates restock request.
         */
        private async void btnRefill_Click(object sender, RoutedEventArgs e)
		{
			Button button = (Button)sender;
			button.IsEnabled = false;
			try
			{
				//Get selected restock request 
				AlertItem selectedAlert = (AlertItem)button.Tag;

				//Process refills
				RunnerService service = new RunnerService(connectionString);
				await service.Refill(selectedAlert.BinID, selectedAlert.RequestID);

				//Refresh alert list
				await LoadAlerts();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Exception: {ex}",
					"Refill Error",
					MessageBoxButton.OK);

				return;
			}
			finally
			{
				//Re-enable button
				button.IsEnabled = true;
			}
		}
	}
}