using System;
using System.Data.SqlClient;

namespace Avtozapchasti
{
    internal class DB
    {
        static string pcName = Environment.MachineName;
        static SqlConnection sqlCon = new SqlConnection($"Data Source={pcName}\\SQLEXPRESS01;Initial Catalog=avtozapchasti_2;Integrated Security=True;Encrypt=False;MultipleActiveResultSets=true");

        static public void OpenConnection()
        {
            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();
        }
        static public void CloseConnection()
        {
            if (sqlCon.State == System.Data.ConnectionState.Open)
                sqlCon.Close();
        }
        static public SqlConnection GetConnection()
        {
            return sqlCon;
        }
    }
}
