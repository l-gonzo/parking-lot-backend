/* // /Data/UserRepository.cs
using System.Collections.Generic;
using System.Data.SqlClient;
using ParkingLot.Data;

namespace ParkingLot.Models
{
    public class UserRepository
    {
        private readonly Connection _connection;

        public UserRepository()
        {
            _connection = new Connection();
        }

        public List<User> GetAll()
        {
            var users = new List<User>();

            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "SELECT user_id, user_name, email, password, description, photo FROM Users";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Password = reader.GetString(3),
                    Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Photo = reader.IsDBNull(5) ? null : (byte[])reader[5]
                });
            }

            return users;
        }

        public User? GetById(int id)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "SELECT user_id, user_name, email, password, description, photo FROM Users WHERE user_id = @id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Password = reader.GetString(3),
                    Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Photo = reader.IsDBNull(5) ? null : (byte[])reader[5]
                };
            }

            return null;
        }

        public void Create(User user)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"INSERT INTO Users (user_name, email, password, description, photo) 
                          VALUES (@name, @mail, @pass, @desc, @photo)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", user.UserName);
            cmd.Parameters.AddWithValue("@mail", user.Email);
            cmd.Parameters.AddWithValue("@pass", user.Password);
            cmd.Parameters.AddWithValue("@desc", (object?)user.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@photo", (object?)user.Photo ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void Update(User user)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"UPDATE Users SET user_name = @name, email = @mail, password = @pass, 
                          description = @desc, photo = @photo WHERE user_id = @id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", user.UserId);
            cmd.Parameters.AddWithValue("@name", user.UserName);
            cmd.Parameters.AddWithValue("@mail", user.Email);
            cmd.Parameters.AddWithValue("@pass", user.Password);
            cmd.Parameters.AddWithValue("@desc", (object?)user.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@photo", (object?)user.Photo ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "DELETE FROM Users WHERE user_id = @id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
 */