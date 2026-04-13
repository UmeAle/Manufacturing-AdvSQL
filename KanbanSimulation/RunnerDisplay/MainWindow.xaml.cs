/*
 * FILE             : MainWindow.xaml.cs
 * PROJECT          : KanbanSimulation - Andon Display
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This file controls the main Andon display window.
 *                    It periodically retrieves workstation alerts from
 *                    the database and displays them in the UI.
 *                    A DispatcherTimer is used to automatically refresh
 *                    alerts every 2 seconds.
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
       * DESCRIPTION  : Initializes the main window and starts a timer
       *                that refreshes Andon alerts every 1 second.
       *
       * PARAMETERS   : NONE
       *
       * RETURNS      : NONE
       */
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
         * PARAMETERS   : sender - timer object triggering the event
         *                EventArgs e - event arguments
         * RETURNS      : NONE
         */
		private async void Timer_Tick(object sender, EventArgs e)
		{
			await LoadAlerts();
		}

		/*
         * FUNCTION     : LoadAlerts
         * DESCRIPTION  : Retrieves current Andon alerts from the database
         *                using the AndonService class and updates the UI list.
         *                Each alert shows; Workstation name, Part name required
         *                and Current quantity remaining
         * PARAMETERS   : NONE
         * RETURNS      : NONE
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

		private async void btnRefill_Click(object sender, RoutedEventArgs e)
		{
			Button button = (Button)sender;
			button.IsEnabled = false;
			try
			{
				AlertItem selectedAlert = (AlertItem)button.Tag;

				RunnerService service = new RunnerService(connectionString);
				await service.Refill(selectedAlert.BinID, selectedAlert.RequestID);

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
				button.IsEnabled = true;
			}
		}
	}
}