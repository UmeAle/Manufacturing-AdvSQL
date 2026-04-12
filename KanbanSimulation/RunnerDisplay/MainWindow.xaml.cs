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

namespace WorkstationAndonDisplay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string? connectionString;
        private Config config;
        private Data data;
        private DispatcherTimer timer;
        private string stationCode;
        public MainWindow(string stationCode)
        {
            InitializeComponent();
            this.stationCode = stationCode;
            config = new Config();
            connectionString = config.GetConnstring();
            data = new Data(connectionString);

            // Timer found here: https://stackoverflow.com/questions/24210046/c-sharp-wpf-how-to-auto-refresh-the-ui-after-run-it
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            _ = RefreshAndonDisplay();
        }

        private async void Timer_Tick(object? sender, EventArgs e)
        {
            await RefreshAndonDisplay();
        }

        private async Task RefreshAndonDisplay()
        {
            try
            {
                List<AndonData> parts = await data.GetAndonData(stationCode);
                UpdateUi(parts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to refresh Andon display: {ex.Message}");
            }
        }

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