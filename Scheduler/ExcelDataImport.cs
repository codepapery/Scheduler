using System;
using System.Data;
using System.Data.OleDb;

namespace Scheduler
{
    class ExcelDataImport
    {
        private DataSet ds;
        private OleDbConnection cn;
        public string filename;
        public string ErrorMessage;
        public DataTable tb;

        public ExcelDataImport(string filename)
        {
            this.filename = @filename;
        }

        public bool Connection()
        {
            // Строка подключения
            string ConnectionString;
            if (filename.EndsWith("xls"))
                ConnectionString = String.Format($"Provider=Microsoft.Jet.OLEDB.4.0; Data Source={filename}; Extended Properties=Excel 8.0;");
            else ConnectionString = String.Format($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filename};Extended Properties=\"Excel 12.0;HDR=YES;\"");

            // Открываем соединение
            ds = new DataSet("EXCEL");
            cn = new OleDbConnection(ConnectionString);
            try
            {
                cn.Open();
            }
            catch (OleDbException e)
            {
                ErrorMessage = "";
                for (int i = 0; i < e.Errors.Count; i++)
                {
                    ErrorMessage += "Message: " + e.Errors[i].Message +
                                     " Source: " + e.Errors[i].Source +
                                     " SQLState: " + e.Errors[i].SQLState;
                }
                return false;
            }
            catch (InvalidOperationException)
            {
                ErrorMessage = "Ошибка! Поставщик \"Microsoft.ACE.OLEDB.12.0\" не зарегистрирован на локальном компьютере.";
                return false;
            }

            return true;
        }

        public bool ImportTable(string NameSheet)
        {
            // Выбираем все данные с листа
            string select = $"SELECT * FROM [{NameSheet}]";   //$"SELECT * FROM [{NameSheet}A5:AE7]"
            OleDbDataAdapter ad = new OleDbDataAdapter(select, cn);
            try
            {
                ad.Fill(ds);
            }
            catch (OleDbException)
            {
                ErrorMessage = $"Ошибка! Проверьте имя файла {filename} и название листа {NameSheet}.";
                return false;
            }
            tb = ds.Tables[0];
            for (int i = 6; i < tb.Columns.Count; i++)
                if (tb.Columns[i].DataType == typeof(DateTime) && NameSheet == "Табель$")
                    ConvertColumnType(tb, tb.Columns[i].ColumnName, typeof(Double));
            cn.Close();
            return true;
        }

        private void ConvertColumnType(DataTable dt, string columnName, Type newType)
        {
            using (DataColumn dc = new DataColumn(columnName + "_new", newType))
            {
                // Add the new column which has the new type, and move it to the ordinal of the old column
                int ordinal = dt.Columns[columnName].Ordinal;
                dt.Columns.Add(dc);
                dc.SetOrdinal(ordinal);

                // Get and convert the values of the old column, and insert them into the new
                foreach (DataRow dr in dt.Rows)
                    dr[dc.ColumnName] = Convert.ChangeType(dr[columnName], newType);

                // Remove the old column
                dt.Columns.Remove(columnName);

                // Give the new column the old column's name
                dc.ColumnName = columnName;
            }
        }
    }
}