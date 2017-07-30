using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Scheduler
{
    public partial class MainWindow : Window
    {
        private SettingsStruct MainSettings;
        private List<Worker> Staff;
        private int id;
        private DateTime MinStartShift, MaxEndShift;

        public MainWindow()
        {
            InitializeComponent();
            MinStartShift = MaxEndShift = DateTime.Today;
            LoadingSettings();
            DPSchedule.BlackoutDates.AddDatesInPast();
            DPSchedule.SelectedDate = DateTime.Today;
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

                Staff = new List<Worker>();
                id = 0;
                foreach (DataRow row in edi.tb.Rows)
                    if (row[1].ToString() == "Оффлайн")
                        SearchAndAddWorker(row);

                if (!edi.Connection())
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable("Табель$"))
                {
                    LeftTxtBlock.Text = edi.ErrorMessage;
                    return;
                }

                foreach (DataRow row in edi.tb.Rows)
                {
                    int curday = DPSchedule.SelectedDate.Value.Day;
                    int offsetday = 5 + curday;
                    int idx = Staff.FindIndex(x => x.FullName == row[4].ToString());
                    if (idx != -1)
                    {
                        if(row[offsetday].GetType() == typeof(DateTime))
                        {
                            DateTime date = Convert.ToDateTime(row[offsetday]);
                            Staff[idx].TimeSheet = date.ToOADate() - 1;
                        }
                        else Staff[idx].TimeSheet = Convert.ToDouble(row[offsetday]);
                    }
                }

                foreach (Worker man in Staff)
                    GenerateSchedule(man);
                DGEmployee.ItemsSource = Staff;
            }
        }

        private void SearchAndAddWorker(DataRow row)
        {
            int curday = DPSchedule.SelectedDate.Value.Day;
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

        private void GenerateSchedule(Worker man)
        {
            DateTime Start;
            if (man.WorkHours != 12) return;
            for (int A = 60; A <= 120; A += 15)
                for (int B = 75; B <= 135; B += 15)
                    for (int C = 90; C <= 150; C += 15)
                        for (int D = 75; D <= 135; D += 15)
                            for (int E = 90; E <= 150; E += 15)
                                if (A + B + C + D + E == 600)
                                {
                                    Start = man.StartShift;
                                    Start = Start.AddMinutes(A);
                                    man.Schedule1 = Start.ToString("t", CultureInfo.CreateSpecificCulture("fr-fr")) + " - " + 
                                        Start.AddMinutes(15).ToString("t", CultureInfo.CreateSpecificCulture("fr-fr"));
                                    Start = Start.AddMinutes(B);
                                    man.Schedule2 = Start.ToString("t", CultureInfo.CreateSpecificCulture("fr-fr")) + " - " + 
                                        Start.AddMinutes(30).ToString("t", CultureInfo.CreateSpecificCulture("fr-fr"));
                                    Start = Start.AddMinutes(C);
                                    man.Schedule3 = Start.ToString("t", CultureInfo.CreateSpecificCulture("fr-fr")) + " - " +
                                        Start.AddMinutes(15).ToString("t", CultureInfo.CreateSpecificCulture("fr-fr"));
                                    Start = Start.AddMinutes(D);
                                    man.Schedule4 = Start.ToString("t", CultureInfo.CreateSpecificCulture("fr-fr")) + " - " +
                                        Start.AddMinutes(30).ToString("t", CultureInfo.CreateSpecificCulture("fr-fr"));
                                    Start = Start.AddMinutes(E);
                                    man.Schedule5 = Start.ToString("t", CultureInfo.CreateSpecificCulture("fr-fr")) + " - " +
                                        Start.AddMinutes(15).ToString("t", CultureInfo.CreateSpecificCulture("fr-fr"));
                                    break;
                                }
        }
    }
}
