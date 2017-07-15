using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Scheduler
{
    public partial class MainWindow : Window
    {
        private SettingsStruct MainSettings;
        private ObservableCollection<Worker> Staff;
        private int id;
        private DateTime MinStartShift, MaxEndShift;
        private int[][] Scheduler;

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
            int count = 0;
            for(DateTime start = MinStartShift; start < MaxEndShift; start = start.AddMinutes(5))
            {
                label.Add(start.ToShortTimeString() + "-" + start.AddMinutes(5).ToShortTimeString() +
                    "\n[100%]");
                count++;
            }
            Scheduler = new int[id][];
            for (int i = 0; i < id; i++)
            {
                Scheduler[i] = new int[count + 1];
                Scheduler[i][0] = i + 1;
            }
            foreach(string str in label)
            {
                DataGridTextColumn column = new DataGridTextColumn();
                column.Header = str;
                column.IsReadOnly = true;
                column.Binding = new Binding(String.Format($"[{label.LastIndexOf(str) + 1}]"));
                DGSchedule.Columns.Add(column);
            }
            DGSchedule.ItemsSource = Scheduler;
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

        private void DGSchedule_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DataGrid dg = sender as DataGrid;
            int[] array = (int[])dg.CurrentItem;
            int col = dg.CurrentColumn.DisplayIndex, row = array[0] - 1;
            if (Scheduler[row][col] == 1) Scheduler[row][col] = 0;
            else Scheduler[row][col] = 1;
            int count = 0;
            for (int i = 0; i < id; i++)
                if (Scheduler[i][col] == 1) count++;
            int freepercent = 100 - count * 100 / id;
            string header = dg.CurrentColumn.Header.ToString();
            int idx = header.IndexOf('[');
            header = header.Remove(idx + 1);
            header += $"{freepercent}%]";
            dg.CurrentColumn.Header = header;
            DGSchedule.ItemsSource = null;
            DGSchedule.ItemsSource = Scheduler;
        }

        private void DGSchedule_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            DataGrid dg = sender as DataGrid;
            int col = dg.CurrentColumn.DisplayIndex;
            if (e.Key == Key.Space && col != 0)
            {
                int[] array = (int[])dg.CurrentItem;
                int row = array[0] - 1;
                if (Scheduler[row][col] == 1) Scheduler[row][col] = 0;
                else Scheduler[row][col] = 1;
                int count = 0;
                for (int i = 0; i < id; i++)
                    if (Scheduler[i][col] == 1) count++;
                int freepercent = 100 - count * 100 / id;
                string header = dg.CurrentColumn.Header.ToString();
                int idx = header.IndexOf('[');
                header = header.Remove(idx + 1);
                header += $"{freepercent}%]";
                dg.CurrentColumn.Header = header;
                DGSchedule.ItemsSource = null;
                DGSchedule.ItemsSource = Scheduler;
                SelectCellByIndex(DGSchedule, row, col);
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

        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                    return (T)child;
                else
                {
                    T childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        public static DataGridCell GetCell(DataGrid dataGrid, DataGridRow rowContainer, int column)
        {
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                if (presenter == null)
                {
                    /* if the row has been virtualized away, call its ApplyTemplate() method
                     * to build its visual tree in order for the DataGridCellsPresenter
                     * and the DataGridCells to be created */
                    rowContainer.ApplyTemplate();
                    presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                }
                if (presenter != null)
                {
                    DataGridCell cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    if (cell == null)
                    {
                        /* bring the column into view
                         * in case it has been virtualized away */
                        dataGrid.ScrollIntoView(rowContainer, dataGrid.Columns[column]);
                        cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    }
                    return cell;
                }
            }
            return null;
        }

        public static void SelectCellByIndex(DataGrid dataGrid, int rowIndex, int columnIndex)
        {
            if (!dataGrid.SelectionUnit.Equals(DataGridSelectionUnit.Cell))
                throw new ArgumentException("The SelectionUnit of the DataGrid must be set to Cell.");

            if (rowIndex < 0 || rowIndex > (dataGrid.Items.Count - 1))
                throw new ArgumentException(string.Format("{0} is an invalid row index.", rowIndex));

            if (columnIndex < 0 || columnIndex > (dataGrid.Columns.Count - 1))
                throw new ArgumentException(string.Format("{0} is an invalid column index.", columnIndex));

            dataGrid.SelectedCells.Clear();

            object item = dataGrid.Items[rowIndex]; //=Product X
            DataGridRow row = dataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex) as DataGridRow;
            if (row == null)
            {
                dataGrid.ScrollIntoView(item);
                row = dataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex) as DataGridRow;
            }
            if (row != null)
            {
                DataGridCell cell = GetCell(dataGrid, row, columnIndex);
                if (cell != null)
                {
                    DataGridCellInfo dataGridCellInfo = new DataGridCellInfo(cell);
                    dataGrid.SelectedCells.Add(dataGridCellInfo);
                    cell.Focus();
                }
            }
        }
    }
}
