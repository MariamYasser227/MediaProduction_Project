using System;
using Microsoft.Data.SqlClient;

namespace MediaProduction.Models
{
    public static class DataConnection
    {
        public static string ConnectionString = "Server=.\\SQLEXPRESS;Database=MediaProduction;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}