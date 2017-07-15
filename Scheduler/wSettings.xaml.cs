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

namespace Scheduler
{
    /// <summary>
    /// Логика взаимодействия для wSettings.xaml
    /// </summary>
    public partial class wSettings : Window
    {
        public SettingsStruct dwSettings;

        public wSettings(SettingsStruct ss)
        {
            InitializeComponent();
            tbSchedule.Text = ss.fnSchedule;
            tbNLSchedule.Text = ss.fnListNameS;
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            dwSettings = new SettingsStruct()
            {
                fnSchedule = tbSchedule.Text,
                fnListNameS = tbNLSchedule.Text
            };
            this.DialogResult = true;
        }
    }
}
