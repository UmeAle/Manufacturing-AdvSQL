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
using WorkstationAndonDisplay.Config;
using WorkstationSimulationWindow.Model;
using WorkstationSimulationWindow.Services;

/*
 * FILE             : MainWindow.xaml.cs
 * PROJECT          : KanbanSimulation - RunnerDisplay
 * PROGRAMMERS      : Eumee Garcia and Jeff Tieng
 * FIRST VERSION    : 2026-04-11
 * DESCRIPTION      : This file is the simulation window
 */

namespace WorkstationSimulationWindow
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private readonly string connectionString;
		private readonly Config config;
		private readonly SimulationService service;
		private List<WorkstationData> workstations;
		private CancellationTokenSource? simulationCts;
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

			service = new SimulationService(connectionString);

			Loaded += MainWindow_Loaded;
		}

		/*
		* FUNCTION         : MainWindow_Loaded
		* DESCRIPTION      : Event handler for when the window is loaded
		*/
		private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
		{
			await LoadWorkstations();
		}

		private async Task LoadWorkstations()
		{
			workstations = await service.GetWorkstations();

			cmbWorkstationSelect.ItemsSource = workstations;
			cmbWorkstationSelect.DisplayMemberPath = "DisplayText";
			cmbWorkstationSelect.SelectedValuePath = "WorkstationID";
			cmbWorkstationSelect.SelectedIndex = 0;
		}

		/*
		* FUNCTION         : btnRun_Click
		* DESCRIPTION      : Event handler for when the run button is pressed
		*/
		private async void btnRun_Click(object sender, RoutedEventArgs e)
		{
			if (cmbWorkstationSelect.SelectedItem == null)
			{
				MessageBox.Show("Please select a workstation.",
					"Selection Error",
					MessageBoxButton.OK);
				return;
			}

			if (simulationCts != null)
			{
				MessageBox.Show("Simulation is already running.",
					"Run Error",
					MessageBoxButton.OK);
				return;
			}

			try
			{
				WorkstationData selectedWorkstation = (WorkstationData)cmbWorkstationSelect.SelectedItem;

				int workstationID = selectedWorkstation.WorkstationID;
				string employeeExperienceLevel = selectedWorkstation.EmployeeExperienceLevel;

				simulationCts = new CancellationTokenSource();

				btnRun.IsEnabled = false;
				btnStop.IsEnabled = true;
				cmbWorkstationSelect.IsEnabled = false;

				await service.RunSimulationLoop(
					workstationID,
					employeeExperienceLevel,
					simulationCts.Token);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message,
					"Simulation Error",
					MessageBoxButton.OK);
			}
			finally
			{
				simulationCts = null;
				btnRun.IsEnabled = true;
				btnStop.IsEnabled = false;
				cmbWorkstationSelect.IsEnabled = true;
			}
		}

		/*
		* FUNCTION         : btnStop_Click
		* DESCRIPTION      : Event handler for when the stop button is pressed
		*/
		private void btnStop_Click(object sender, RoutedEventArgs e)
		{
			simulationCts?.Cancel();
		}
	}
}