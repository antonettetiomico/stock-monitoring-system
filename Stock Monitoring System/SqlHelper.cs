using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using MySql.Data;
using System.Threading.Tasks;

namespace Stock_Monitoring_System
{
    public class SqlHelper
    {
        MySqlConnection conn;

        public SqlHelper(string connectionString)
        {
            conn = new MySqlConnection(connectionString);
        }

        public bool IsConnection
        {
            get
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    conn.Open();

                return true;
            }
        }
    }
}
