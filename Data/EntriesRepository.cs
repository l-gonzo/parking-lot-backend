using System.Collections.Generic;
using System.Data.SqlClient;
using ParkingLot.Models;

namespace ParkingLot.Data
{
    public class EntriesRepository
    {
        private readonly Connection _connection;

        public EntriesRepository()
        {
            _connection = new Connection();
        }

        private void ValidateVehicleIsNotInside(SqlConnection conn, SqlTransaction transaction, int vehicleId)
        {
            string selectQuery = @"SELECT is_inside FROM Vehicles WHERE vehicle_id = @vehicleId";

            using var selectCmd = new SqlCommand(selectQuery, conn, transaction); 
            selectCmd.Parameters.AddWithValue("@vehicleId", vehicleId);

            using var reader = selectCmd.ExecuteReader();

            if (reader.Read())
            {
                bool isInside = !reader.IsDBNull(0) && reader.GetBoolean(0);
                if (isInside)
                {
                    throw new InvalidOperationException("The car is currently inside");
                }
            }
        }

        public Entries AddEntry(int vehicleId, int userId, int entryGateNumber)
        {
            using var conn = _connection.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                ValidateVehicleIsNotInside(conn, transaction, vehicleId);

                string insertQuery = @"INSERT INTO VehicleEntries (vehicle_id, user_id, entry_gate_number)
                               OUTPUT INSERTED.*
                               VALUES (@vehicleId, @userId, @entryGateNumber);";

                using var insertCmd = new SqlCommand(insertQuery, conn, transaction);
                insertCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                insertCmd.Parameters.AddWithValue("@userId", userId);
                insertCmd.Parameters.AddWithValue("@entryGateNumber", entryGateNumber);

                Entries entry = null;

                using (var reader = insertCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        entry = new Entries
                        {
                            Folio = reader.GetInt32(reader.GetOrdinal("folio")),
                            VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                            EntryDate = reader.GetDateTime(reader.GetOrdinal("entry_date")),
                            EntryGateNumber = reader.GetInt32(reader.GetOrdinal("entry_gate_number")),
                            Barcode = reader.GetString(reader.GetOrdinal("barcode")),
                        };
                    }
                }

                string updateQuery = @"UPDATE Vehicles SET is_inside = 1 WHERE vehicle_id = @vehicleId";

                using var updateCmd = new SqlCommand(updateQuery, conn, transaction);
                updateCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                updateCmd.ExecuteNonQuery();

                transaction.Commit();
                return entry;
            }
            catch
            {
                transaction.Rollback();
                return null;
            }
        }

        public Entries GetLastEntryByVehicleId(int vehicleId)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                            WITH LastEntries AS (
                                SELECT ve.*
                                FROM VehicleEntries ve
                                INNER JOIN (
                                    SELECT vehicle_id, MAX(entry_date) AS max_entry
                                    FROM VehicleEntries
                                    WHERE vehicle_id = @vehicleId
                                    GROUP BY vehicle_id
                                ) ult
                                ON ve.vehicle_id = ult.vehicle_id AND ve.entry_date = ult.max_entry
                            )

                            SELECT ue.*
                            FROM LastEntries ue
                            LEFT JOIN VehicleExits vx
                                ON ue.folio = vx.folio
                            WHERE vx.exit_id IS NULL;
                            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@vehicleId", vehicleId);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Entries
                {
                    Folio = reader.GetInt32(reader.GetOrdinal("folio")),
                    VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    EntryDate = reader.GetDateTime(reader.GetOrdinal("entry_date")),
                    EntryGateNumber = reader.GetInt32(reader.GetOrdinal("entry_gate_number")),
                    Barcode = reader.GetString(reader.GetOrdinal("barcode")),
                };
            }

            return null;

        }

        public List<EntriesPerDay> GetEntriesPerDay(int userId, DateTime startDate, DateTime endDate)
        {
            var result = new List<EntriesPerDay>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                SELECT 
                    CAST(entry_date AS DATE) AS entry_day,
                    COUNT(*) AS total_entries
                FROM 
                    VehicleEntries
                WHERE entry_date BETWEEN @start AND @end AND user_id = @userId
                GROUP BY CAST(entry_date AS DATE)
                ORDER BY entry_day;
            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@start", startDate);
            cmd.Parameters.AddWithValue("@end", endDate);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new EntriesPerDay
                {
                    EntryDateLabel = reader.GetDateTime(0).ToString("yyyy-MM-dd"),
                    TotalEntries = reader.GetInt32(1)
                });
            }

            return result;
        }

        public List<EntriesPerDay> GetAllEntriesPerDay(DateTime startDate, DateTime endDate)
        {
            var result = new List<EntriesPerDay>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                SELECT 
                    CAST(entry_date AS DATE) AS entry_day,
                    COUNT(*) AS total_entries
                FROM 
                    VehicleEntries
                WHERE entry_date BETWEEN @start AND @end
                GROUP BY CAST(entry_date AS DATE)
                ORDER BY entry_day;
            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@start", startDate);
            cmd.Parameters.AddWithValue("@end", endDate);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new EntriesPerDay
                {
                    EntryDateLabel = reader.GetDateTime(0).ToString("yyyy-MM-dd"),
                    TotalEntries = reader.GetInt32(1)
                });
            }

            return result;
        }

        public List<EntriesByVehicleType> GetEntriesByVehicleType(int userID, DateTime startDate, DateTime endDate)
        {
            var result = new List<EntriesByVehicleType>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                    SELECT 
                        vt.vehicle_type,
                        COUNT(*) AS count
                    FROM 
                        VehicleEntries ve
                    INNER JOIN 
                        Vehicles v ON ve.vehicle_id = v.vehicle_id
                    INNER JOIN 
                        VehicleTypes vt ON v.vehicle_type_id = vt.type_id
                    WHERE 
                        ve.user_id = @userID AND
                        ve.entry_date BETWEEN @start AND @end
                    GROUP BY 
                        vt.vehicle_type
                    ORDER BY 
                        count DESC;
                ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userID", userID);
            cmd.Parameters.AddWithValue("@start", startDate);
            cmd.Parameters.AddWithValue("@end", endDate);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new EntriesByVehicleType
                {
                    VehicleType = reader.GetString(0),
                    Count = reader.GetInt32(1)
                });
            }

            return result;
        }

        public List<EntriesByVehicleType> GetAllEntriesByVehicleType(DateTime startDate, DateTime endDate)
        {
            var result = new List<EntriesByVehicleType>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"
                    SELECT 
                        vt.vehicle_type,
                        COUNT(*) AS count
                    FROM 
                        VehicleEntries ve
                    INNER JOIN 
                        Vehicles v ON ve.vehicle_id = v.vehicle_id
                    INNER JOIN 
                        VehicleTypes vt ON v.vehicle_type_id = vt.type_id
                    WHERE 
                        ve.entry_date BETWEEN @start AND @end
                    GROUP BY 
                        vt.vehicle_type
                    ORDER BY 
                        count DESC;
                ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@start", startDate);
            cmd.Parameters.AddWithValue("@end", endDate);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new EntriesByVehicleType
                {
                    VehicleType = reader.GetString(0),
                    Count = reader.GetInt32(1)
                });
            }

            return result;
        }
    }
}