using System;
using System.Data.SqlClient;

namespace Avtozapchasti
{
    internal class DB
    {
        SqlConnection sqlCon = new SqlConnection("Data Source=DESKTOP-5GUTLCB\\SQLEXPRESS;Initial Catalog=avtozapchasti_2;Integrated Security=True;Encrypt=False;MultipleActiveResultSets=true");

        public void OpenConnection()
        {
            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();
        }
        public void CloseConnection()
        {
            if (sqlCon.State == System.Data.ConnectionState.Open)
                sqlCon.Close();
        }
        public SqlConnection GetConnection()
        {
            return sqlCon;
        }
    }
}
