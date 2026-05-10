using System;
using Npgsql;

namespace Infrastructure.DataContext
{
    public class Data
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Database=exam;Username=postgres;Password=340025201";
        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
