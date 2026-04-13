/*
 * FILE			         : MainWindow.xaml.cs
 * PROJECT		         : KanbanSimulation - WorkstationAndonDisplay
 * PROGRAMMERS	         : Eumee Garcia and Jeff Tieng
 * FIRST VERSION         : 2026-03-11
 * DESCRIPTION	         : The purpose of this class is to display real-time 
 *                         workstation inventory levels and indicates when runner
 *                         assistance is required.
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
        //Database connection string
        private readonly string? connectionString;

        //Reads connection stirng form App.config
        private readonly Config config;

        //Database access helper
        private readonly Data data;

        //Timer for auto-refresh
        private readonly DispatcherTimer timer;

        //Workstation identifier 
        private readonly string stationCode;

        //Prevents overlapping refresh calls 
        private bool isRefreshing = false;

        public MainWindow(string stationCode)
        {
            InitializeComponent();
            this.stationCode = stationCode;

            //Display workstation title
            StationCodeText.Text = $"WORKSTATION {stationCode.ToUpper()} ANDON DISPLAY";
            config = new Config();

            connectionString = config.GetConnstring();

            //Validate connection string 
            if (connectionString == null)
            {
                MessageBox.Show(
                    "Please check connection string inside the configuration file.",
                    "Connection String Error",
                    MessageBoxButton.OK);

				Application.Current.Shutdown();
                return;
			}

            // Initializes database helper 
			data = new Data(connectionString);

            // Timer found here: https://stackoverflow.com/questions/24210046/c-sharp-wpf-how-to-auto-refresh-the-ui-after-run-it
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            _ = RefreshAndonDisplay();
        }

        /*
         * FUNCTION    : Timer_Tick
         * DESCRIPTION : Refreshes workstation inventory display.
         */
        private async void Timer_Tick(object? sender, EventArgs e)
        {
            await RefreshAndonDisplay();
        }


        /*
         * FUNCTION    : RefreshAndonDisplay
         * DESCRIPTION : Retrieves workstation inventory data
         *               and updates UI elements.
         */
        private async Task RefreshAndonDisplay()
        {
            //Prevent overlapping refresh calls
            if (isRefreshing)
            {
                return;
            }

            try
            {
                isRefreshing = true;

                //Retrieve workstation inventory 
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
         * FUNCTION    : UpdateUi
         * DESCRIPTION : Updates progress bars and runner signal
         *               based on part inventory levels.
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

                // If any bin is low, runner assistance is required 
                if (part.IsLow)
                {
                    runnerNeeded = true;
                }
            }

            // Change signal colour
            RunnerSignal.Fill = runnerNeeded ? Brushes.Red : Brushes.Green;
        }
    }
}