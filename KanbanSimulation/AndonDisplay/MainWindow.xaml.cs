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
using AndonDisplay.Services;
using AndonDisplay.Model;
using System;

namespace AndonDisplay
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();

            timer.Interval = TimeSpan.FromSeconds(2);

            timer.Tick += Timer_Tick;

            timer.Start();

            LoadAlerts();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            LoadAlerts();
        }

        private void LoadAlerts()
        {
            AndonService service = new AndonService();

            List<AndonItem> alerts = service.GetAlerts();

            alertList.Items.Clear();

            foreach (AndonItem item in alerts)
            {
                alertList.Items.Add(item.Workstation + " needs " + item.PartName + " (" + item.CurrentCount + " left)");
            }
        }
    }
}