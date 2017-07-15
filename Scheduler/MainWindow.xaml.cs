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

        public MainWindow()
        {
            InitializeComponent();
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
                foreach (DataRow row in edi.tb.Rows)
                    if (row[1].ToString() == "Оффлайн")
                        SearchAndAddWorker(row);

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
                    Staff.Add(new Worker(row[4].ToString(), row[offsetday].ToString()));
            }
            catch (IndexOutOfRangeException)
            {
                LeftTxtBlock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
            }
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
