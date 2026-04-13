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
		public MainWindow()
		{
			InitializeComponent();
			config = new Config();
			string? conn = config.GetConnstring();

			if (connectionString == null)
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

		private async void btnRun_Click(object sender, RoutedEventArgs e)
		{
			if (cmbWorkstationSelect.SelectedValue == null)
			{
				MessageBox.Show("Please select a workstation.",
					"Selection Error",
					MessageBoxButton.OK);

				return;
			}

			try
			{
				int workstationID = Convert.ToInt32(cmbWorkstationSelect.SelectedValue);

			}
			catch (Exception ex)
			{

			}
		}

		private void btnStop_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}