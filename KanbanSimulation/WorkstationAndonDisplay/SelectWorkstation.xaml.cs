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
using System.Windows.Shapes;
using WorkstationAndonDisplay.Config;
using WorkstationAndonDisplay.Database;

namespace RunnerDisplay
{
    /// <summary>
    /// Interaction logic for SelectWorkstation.xaml
    /// </summary>
    public partial class SelectWorkstation : Window
    {
        private string? connectionString;
        private Config config;
        private Data data;
        public SelectWorkstation()
        {
            InitializeComponent();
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
            LoadWorkstationCodes();
        }

        private async void LoadWorkstationCodes()
        {
            List<string> workstationCodes = await data.GetWorkstationCodes();

            WorkstationComboBox.ItemsSource = workstationCodes;

            if (workstationCodes.Count > 0)
            {
                WorkstationComboBox.SelectedIndex = 0;
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (WorkstationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a workstation.");
                return;
            }

            string selectedWorkstationCode = WorkstationComboBox.SelectedItem.ToString()!;

            MainWindow andonWindow = new MainWindow(selectedWorkstationCode);
            andonWindow.Show();

            this.Close();
        }
    }
}
