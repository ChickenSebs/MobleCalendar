using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace calendar4
{
    internal class DBConnection
    {
        private readonly string connectionString =
    MobleCalendar.Configuration.ProjectSettings.DatabaseConnectionString;

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}