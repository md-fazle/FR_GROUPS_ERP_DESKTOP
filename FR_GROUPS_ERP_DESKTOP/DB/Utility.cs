using Microsoft.IdentityModel.Protocols;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace FR_GROUPS_ERP_DESKTOP.DB
{
    public class Utility
    {
        private readonly string conn;

        public Utility()
        {
            conn = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(conn))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }
        }

        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(conn);
            connection.Open();
            return connection;
        }
    }
}
