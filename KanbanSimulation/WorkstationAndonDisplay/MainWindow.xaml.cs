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
using System.Threading.Tasks;
using WorkstationAndonDisplay.Database;
using WorkstationAndonDisplay.Config;
using WorkstationAndonDisplay.Model;

namespace RunnerDisplay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string? connectionString;
        private readonly Config config;
        private readonly Data data;
        private readonly DispatcherTimer timer;
        private readonly string stationCode;
        private bool isRefreshing = false;

        public MainWindow(string stationCode)
        {
            InitializeComponent();
            this.stationCode = stationCode;
            StationCodeText.Text = $"WORKSTATION {stationCode.ToUpper()} ANDON DISPLAY";
            config = new Config();

            connectionString = config.GetConnstring();

            if (connectionString == null)
            {
                MessageBox.Show(
                    "Please check connection string inside the configuration file.",
                    "Connection String Error",
                    MessageBoxButton.OK);

				Application.Current.Shutdown();
                return;
			}

			data = new Data(connectionString);

            // Timer found here: https://stackoverflow.com/questions/24210046/c-sharp-wpf-how-to-auto-refresh-the-ui-after-run-it
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            _ = RefreshAndonDisplay();
        }

		/*
		* FUNCTION         : Timer_Tick
		* DESCRIPTION      : Event handler for when the timer ticks
		*/
		private async void Timer_Tick(object? sender, EventArgs e)
        {
            await RefreshAndonDisplay();
        }

		/*
		* FUNCTION         : RefreshAndonDisplay
		* DESCRIPTION      : Refreshes andon display
		*/
		private async Task RefreshAndonDisplay()
        {
            if (isRefreshing)
            {
                return;
            }

            try
            {
                isRefreshing = true;
                List<AndonData> parts = await data.GetAndonData(stationCode);
                UpdateUi(parts);
            }
            catch (Exception ex)
            {
                timer.Stop();
                MessageBox.Show($"Failed to refresh Andon display: {ex.Message}");
            }
            finally
            {
                isRefreshing = false;
            }
        }

		/*
		* FUNCTION         : UpdateUi
		* DESCRIPTION      : Update the data grid on the window
		* PARAMETERS       : List<AndonData> parts  : List of parts
		*/
		private void UpdateUi(List<AndonData> parts)
        {
            if (parts.Count == 0)
                return;

            bool runnerNeeded = false;

            foreach (AndonData part in parts)
            {
                switch (part.PartName)
                {
                    case "Harness":
                        HarnessBar.Maximum = part.MaxCapacity;
                        HarnessBar.Value = part.CurrentCount;
                        HarnessCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;

                    case "Reflector":
                        ReflectorBar.Maximum = part.MaxCapacity;
                        ReflectorBar.Value = part.CurrentCount;
                        ReflectorCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;

                    case "Housing":
                        HousingBar.Maximum = part.MaxCapacity;
                        HousingBar.Value = part.CurrentCount;
                        HousingCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;

                    case "Lens":
                        LensBar.Maximum = part.MaxCapacity;
                        LensBar.Value = part.CurrentCount;
                        LensCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;

                    case "Bulb":
                        BulbBar.Maximum = part.MaxCapacity;
                        BulbBar.Value = part.CurrentCount;
                        BulbCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;

                    case "Bezel":
                        BezelBar.Maximum = part.MaxCapacity;
                        BezelBar.Value = part.CurrentCount;
                        BezelCountText.Text = $"{part.CurrentCount} / {part.MaxCapacity}";
                        break;
                }

                if (part.IsLow)
                {
                    runnerNeeded = true;
                }
            }

            RunnerSignal.Fill = runnerNeeded ? Brushes.Red : Brushes.Green;
        }
    }
}