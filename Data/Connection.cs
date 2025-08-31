using System.Data.SqlClient;

namespace ParkingLot.Data
{
     public class Connection
    {
        private readonly string connectionString;

        public Connection()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            connectionString = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
