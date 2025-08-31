using System.Data.SqlClient;
using ParkingLot.Models;

namespace ParkingLot.Data
{
    public class VehicleRepository
    {
        private readonly Connection _connection;

        public VehicleRepository()
        {
            _connection = new Connection();
        }

        public List<Vehicle> GetVehiclesByOwnerId(int ownerId)
        {
            var vehicles = new List<Vehicle>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = "SELECT vehicle_id, license_plate, vehicle_type_id, owner_id FROM Vehicles WHERE owner_id = @ownerId;";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ownerId", ownerId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                vehicles.Add(new Vehicle
                {
                    VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                    LicensePlate = reader.GetString(reader.GetOrdinal("license_plate")),
                    VehicleTypeId = reader.GetInt32(reader.GetOrdinal("vehicle_type_id")),
                    OwnerId = reader.GetInt32(reader.GetOrdinal("owner_id"))
                });
            }

            return vehicles;
        }

        public List<VehicleTypes> GetAllVehicleTypes()
        {
            var vehicleTypes = new List<VehicleTypes>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = "SELECT type_id, vehicle_type, description FROM VehicleTypes;";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                vehicleTypes.Add(new VehicleTypes
                {
                    TypeId = reader.GetInt32(reader.GetOrdinal("type_id")),
                    VehicleType = reader.GetString(reader.GetOrdinal("vehicle_type")),
                    Description = reader.GetString(reader.GetOrdinal("description"))
                });
            }

            return vehicleTypes;
        }

        public int? AddVehicle(string licensePlate, int vehicleTypeId, int ownerId)
        {
            try
            {
                using var conn = _connection.GetConnection();
                conn.Open();

                string query = @"INSERT INTO Vehicles (license_plate, vehicle_type_id, owner_id)
                                OUTPUT INSERTED.vehicle_id
                                VALUES (@licensePlate, @vehicleTypeId, @ownerId);";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@licensePlate", licensePlate);
                cmd.Parameters.AddWithValue("@vehicleTypeId", vehicleTypeId);
                cmd.Parameters.AddWithValue("@ownerId", ownerId);

                object? result = cmd.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : null;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error" + e);
                return null;
            }
        }

        public List<Vehicle> GetVehiclesByUser(int userId)
        {
            var vehicles = new List<Vehicle>();

            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"SELECT vehicle_id, license_plate, vehicle_type_id, owner_id, is_inside FROM Vehicles WHERE owner_id = @userId;";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);

            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                vehicles.Add(new Vehicle
                {
                    VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                    LicensePlate = reader.GetString(reader.GetOrdinal("license_plate")),
                    VehicleTypeId = reader.GetInt32(reader.GetOrdinal("vehicle_type_id")),
                    OwnerId = reader.GetInt32(reader.GetOrdinal("owner_id")),
                    IsInside = reader.GetBoolean(reader.GetOrdinal("is_inside"))
                });
            }

            return vehicles;
        }

        public Vehicle GetVehicleById(int vehicleId)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            string query = @"SELECT * FROM Vehicles INNER JOIN VehicleTypes ON Vehicles.vehicle_type_id = VehicleTypes.type_id AND vehicle_id = @vehicleId;";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@vehicleId", vehicleId);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Vehicle
                {
                    VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                    LicensePlate = reader.GetString(reader.GetOrdinal("license_plate")),
                    VehicleTypeId = reader.GetInt32(reader.GetOrdinal("vehicle_type_id")),
                    OwnerId = reader.GetInt32(reader.GetOrdinal("owner_id")),
                    VehicleType = reader.GetString(reader.GetOrdinal("vehicle_type")),
                    Description = reader.GetString(reader.GetOrdinal("description")),
                    IsInside = reader.GetBoolean(reader.GetOrdinal("is_inside"))
                };
            }

            return null;
        }

        public List<Vehicle> GetAllVehicles()
        {
            var list = new List<Vehicle>();

            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "SELECT vehicle_id, license_plate, is_inside, owner_id FROM Vehicles";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Vehicle
                {
                    VehicleId = reader.GetInt32(reader.GetOrdinal("vehicle_id")),
                    LicensePlate = reader.GetString(reader.GetOrdinal("license_plate")),
                    OwnerId = reader.GetInt32(reader.GetOrdinal("owner_id")),
                    IsInside = reader.GetBoolean(reader.GetOrdinal("is_inside"))
                });
            }

            return list;
        }

        public void DeleteVehicle(int id)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "DELETE FROM Vehicles WHERE vehicle_id = @id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

    }
}