using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Scheduler
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Worker> Staff;
        public MainWindow()
        {
            InitializeComponent();
            RightTxtBlock.Text = "Сегодня: " + DateTime.Today.ToShortDateString();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (((MenuItem)sender).Header.ToString() == "Выход")
                Application.Current.Shutdown();

            if (((MenuItem)sender).Header.ToString() == "О программе")
                MessageBox.Show("Планировщик перерывов.\nАвтор: Маторыкин С.А.", "О программе");

            if (((MenuItem)sender).Header.ToString() == "Извлечь данные")
            {
                ExcelDataImport edi = new ExcelDataImport(ckDiscrete.fnSchedule);
                if (!edi.Connection())
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable(ckDiscrete.fnListNameS))
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }

                Staff = new ObservableCollection<Worker>();
                foreach (DataRow row in edi.tb.Rows)
                    if (row[1].ToString() == "Оффлайн")
                        SearchAndAddWorker(row);
                TotalFVRSelectedWorkers();

                DGEmployee.ItemsSource = Staff;
            }
        }
    }
}
