using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Scheduler
{
    public partial class MainWindow : Window
    {
        private SettingsStruct MainSettings;
        private ObservableCollection<Worker> Staff;
        private int id;
        DateTime MinStartShift, MaxEndShift;

        public MainWindow()
        {
            InitializeComponent();
            MinStartShift = MaxEndShift = DateTime.Today;
            LoadingSettings();
            RightTxtBlock.Text = "Сегодня: " + DateTime.Today.ToShortDateString();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (((MenuItem)sender).Header.ToString() == "Настройки")
            {
                wSettings wSettings = new wSettings(MainSettings);
                wSettings.ShowDialog();
                if (wSettings.DialogResult == true)
                {
                    MainSettings = wSettings.dwSettings;
                    SaveSettings();
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Выход")
                Application.Current.Shutdown();

            if (((MenuItem)sender).Header.ToString() == "О программе")
                MessageBox.Show("Планировщик перерывов.\nАвтор: Маторыкин С.А.", "О программе");

            if (((MenuItem)sender).Header.ToString() == "Извлечь данные")
            {
                ExcelDataImport edi = new ExcelDataImport(MainSettings.fnSchedule);
                if (!edi.Connection())
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable(MainSettings.fnListNameS))
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }

                Staff = new ObservableCollection<Worker>();
                id = 0;
                foreach (DataRow row in edi.tb.Rows)
                    if (row[1].ToString() == "Оффлайн")
                        SearchAndAddWorker(row);
                AddNewColumnsInDG();
                DGEmployee.ItemsSource = Staff;
            }
        }

        private void SearchAndAddWorker(DataRow row)
        {
            int curday = DateTime.Now.Day;
            int offsetday = 5 + curday;
            try
            {
                string schema = row[offsetday].ToString();
                if (schema.IndexOf(':') != -1)
                {
                    id++;
                    Staff.Add(new Worker(id, row[4].ToString(), row[offsetday].ToString()));
                }
            }
            catch (IndexOutOfRangeException)
            {
                LeftTxtBlock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
            }
        }

        private void AddNewColumnsInDG()
        {
            foreach(Worker w in Staff)
            {
                if (MinStartShift > w.StartShift || MinStartShift == DateTime.Today)
                    MinStartShift = w.StartShift;
                if (MaxEndShift < w.EndShift || MaxEndShift == DateTime.Today)
                    MaxEndShift = w.EndShift;
            }
            List<string> label = new List<string>();
            for(DateTime start = MinStartShift; start < MaxEndShift; start = start.AddMinutes(5))
                label.Add(start.ToShortTimeString() + "-" + start.AddMinutes(5).ToShortTimeString());
            foreach(string str in label)
            {
                DataGridTextColumn column = new DataGridTextColumn();
                column.Header = str;
                column.IsReadOnly = true;
                DGSchedule.Columns.Add(column);
            }
            DGSchedule.ItemsSource = Staff;
        }

        private void LoadingSettings()
        {
            try
            {
                StreamReader rdSettings = new StreamReader(@"Spreader.INI", System.Text.Encoding.Default);
                List<string> ToWrite = new List<string>();
                while (!rdSettings.EndOfStream)
                {
                    ToWrite.Add(rdSettings.ReadLine());
                }
                MainSettings.FromFile(ToWrite);
            }
            catch (FileNotFoundException)
            {
                MainSettings = new SettingsStruct("e.xlsx", "График$");
                StreamWriter wrSettings = new StreamWriter(@"Spreader.INI", false, System.Text.Encoding.Default);
                List<string> ToWrite = MainSettings.ToFile();
                foreach (string str in ToWrite)
                    wrSettings.WriteLine(str);
                wrSettings.Close();
                LeftTxtBlock.Text = "Создан новый файл: Spreader.INI";
            }
        }

        private void SaveSettings()
        {
            StreamWriter wrSettings = new StreamWriter(@"Spreader.INI", false, System.Text.Encoding.Default);
            List<string> ToWrite = MainSettings.ToFile();
            foreach (string str in ToWrite)
                wrSettings.WriteLine(str);
            wrSettings.Close();
            LeftTxtBlock.Text = "Настройки сохранены в файл: Spreader.INI";
        }
    }
}
