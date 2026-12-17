using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbConnectionFactory
    {
        public static SqlConnection CreateConnection()
        {
            var connString = ConfigurationManager.ConnectionStrings["LibraryDB"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new InvalidOperationException("App.config faylında 'LibraryDB' bağlantı sətri tapılmadı.");
            }
            return new SqlConnection(connString);
        }
    }
}
