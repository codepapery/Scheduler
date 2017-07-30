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
            cn.Close();
            return true;
        }
    }
}