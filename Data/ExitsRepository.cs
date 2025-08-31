using ParkingLot.Models;
using System.Data.SqlClient;


namespace ParkingLot.Data
{
    public class ExitsRepository
    {
        private readonly Connection _connection;
        const int PRICEPERHOUR = 15;

        public ExitsRepository()
        {
            _connection = new Connection();
        }

        private void ValidateVehicleIsNotOutside(SqlConnection conn, SqlTransaction transaction, int vehicleId)
        {
            string selectQuery = @"SELECT is_inside FROM Vehicles WHERE vehicle_id = @vehicleId";

            using var selectCmd = new SqlCommand(selectQuery, conn, transaction); 
            selectCmd.Parameters.AddWithValue("@vehicleId", vehicleId);

            using var reader = selectCmd.ExecuteReader();

            if (reader.Read())
            {
                bool isInside = !reader.IsDBNull(0) && reader.GetBoolean(0);
                if (!isInside)
                {
                    throw new InvalidOperationException("The car is currently outside");
                }
            }
        }

        private double CalculateTotalFee(DateTime entryDate, DateTime exitDate)
        {
            var duration = exitDate - entryDate;
            var hours = Math.Ceiling(duration.TotalHours); 
            return hours * PRICEPERHOUR;
        }


        public Exits AddExit(int vehicleId, int userId, int exitGateNumber, int folio, DateTime? entryDate)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                ValidateVehicleIsNotOutside(conn, transaction, vehicleId);

                if (!entryDate.HasValue)
                {
                    string query = "SELECT entry_date FROM VehicleEntries WHERE folio = @folio";
                    using var cmd = new SqlCommand(query, conn, transaction);
                    cmd.Parameters.AddWithValue("@folio", folio);
                    var result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("No se encontró la fecha de entrada para el folio proporcionado.");

                    entryDate = (DateTime)result;
                }

                DateTime currentDate = DateTime.UtcNow;
                double totalFee = CalculateTotalFee(entryDate.Value, currentDate);

                string insertQuery = @"INSERT INTO VehicleExits (user_id, folio, vehicle_id, exit_gate_number, total_fee)
                               OUTPUT INSERTED.*
                               VALUES (@userId, @folio, @vehicleId, @exitGateNumber, @totalFee);";

                using var insertCmd = new SqlCommand(insertQuery, conn, transaction);
                insertCmd.Parameters.AddWithValue("@userId", userId);
                insertCmd.Parameters.AddWithValue("@folio", folio);
                insertCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                insertCmd.Parameters.AddWithValue("@exitGateNumber", exitGateNumber);
                insertCmd.Parameters.AddWithValue("@totalFee", totalFee);

                Exits exit = null;

                using (var reader = insertCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        exit = new Exits
                        {
                            Folio = reader.GetInt32(reader.GetOrdinal("folio")),
                            VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                            ExitDate = reader.GetDateTime(reader.GetOrdinal("exit_date")),
                            ExitGateNumber = reader.GetInt32(reader.GetOrdinal("exit_gate_number")),
                            TotalFee = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("total_fee"))),
                            EntryDate = entryDate
                        };
                    }
                }

                string updateQuery = @"UPDATE Vehicles SET is_inside = 0 WHERE vehicle_id = @vehicleId";
                using var updateCmd = new SqlCommand(updateQuery, conn, transaction);
                updateCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                updateCmd.ExecuteNonQuery();

                transaction.Commit();
                return exit;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error" + e);
                transaction.Rollback();
                return null;
            }
        }

        public List<Spents> SpentByUserAndPeriod(int userId, DateTime startDate, DateTime endDate)
        {
            var spentByUser = new List<Spents>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                SELECT 
                    user_id,
                    CAST(exit_date AS DATE) AS group_label,
                    SUM(total_fee) AS total_spent
                FROM 
                    VehicleExits
                WHERE 
                    user_id = @userId AND
                    exit_date BETWEEN @startDate AND @endDate
                GROUP BY 
                    user_id, CAST(exit_date AS DATE)
                ORDER BY 
                    group_label;
            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@startDate", startDate);
            cmd.Parameters.AddWithValue("@endDate", endDate);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                spentByUser.Add(new Spents
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    GroupLabel = reader.GetDateTime(reader.GetOrdinal("group_label")).ToString("yyyy-MM-dd"),
                    TotalSpent = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("total_spent")))
                });
            }

            return spentByUser;
        }

        public List<Spents> SpentAllByPeriod(DateTime startDate, DateTime endDate)
        {
            var spentByUser = new List<Spents>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                SELECT 
                    user_id,
                    CAST(exit_date AS DATE) AS group_label,
                    SUM(total_fee) AS total_spent
                FROM 
                    VehicleExits
                WHERE 
                    exit_date BETWEEN @startDate AND @endDate
                GROUP BY 
                    user_id, CAST(exit_date AS DATE)
                ORDER BY 
                    group_label;
            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@startDate", startDate);
            cmd.Parameters.AddWithValue("@endDate", endDate);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                spentByUser.Add(new Spents
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    GroupLabel = reader.GetDateTime(reader.GetOrdinal("group_label")).ToString("yyyy-MM-dd"),
                    TotalSpent = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("total_spent")))
                });
            }

            return spentByUser;
        }

    }
}