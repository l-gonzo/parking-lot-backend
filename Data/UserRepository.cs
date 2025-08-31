using System.Data.SqlClient;
using ParkingLot.Models;
using ParkingLot.Utils;
using System.Text.Json;

namespace ParkingLot.Data
{
    public class UserRepository
    {
        private readonly Connection _connection;

        public UserRepository()
        {
            _connection = new Connection();
        }

        public User? LoginByEmailAndPass(string email, string password)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            string query = "SELECT * FROM Users WHERE email = @email";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string hashedPassword = reader["password"].ToString()!;
                bool isValid = PasswordHasher.VerifyPassword(password, hashedPassword);

                if (isValid)
                {
                    var photoBytes = reader["photo"] as byte[];

                    string? base64Photo = photoBytes != null ? Convert.ToBase64String(photoBytes) : null;

                    return new User
                    {
                        UserId = (int)reader["user_id"],
                        UserName = reader["user_name"].ToString()!,
                        Email = reader["email"].ToString()!,
                        Password = null!, 
                        Description = reader["description"].ToString()!,
                        Photo = base64Photo,
                        MainRole = reader["main_role"].ToString()
                    };
                }
                else
                {
                    return null;
                }
            }

            return null;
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
                    Photo = reader.IsDBNull(5) ? null : Convert.ToBase64String((byte[])reader[5])
                };
            }

            return null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "SELECT user_id, user_name, email, main_role FROM Users";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2),
                    MainRole = reader.GetString(3)
                });
            }

            return users;
        }

        private bool VerifyEmail(string email)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"SELECT email FROM Users WHERE email = @email;";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", email);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Console.WriteLine("Found email: " + reader.GetString(0));
                return true;
            }
            else
            {
                Console.WriteLine("Email not found.");
                return false;
            }
        }

        public bool Create(User user)
        {
            bool existEmail = VerifyEmail(user.Email);
            if (existEmail)
                return false;

            try
            {
                using var conn = _connection.GetConnection();
                conn.Open();

                var query = @"INSERT INTO Users (user_name, email, password, description, photo) 
                  VALUES (@name, @email, @pass, @desc, @photo)";

                string passwordHashed = PasswordHasher.HashPassword(user.Password);

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", user.UserName);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@pass", passwordHashed);
                cmd.Parameters.AddWithValue("@desc", (object?)user.Description ?? DBNull.Value);

                byte[]? photoBytes = null;
                if (!string.IsNullOrEmpty(user.Photo))
                {
                    photoBytes = Convert.FromBase64String(user.Photo);
                }
                cmd.Parameters.AddWithValue("@photo", (object?)photoBytes ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
        }


        public void UpdateSimpleUserInfo(User user)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"UPDATE Users SET user_name = @userName, email = @email, description = @description WHERE user_id = @userId;";

            string passwordHashed = PasswordHasher.HashPassword(user.Password);

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", user.UserId);
            cmd.Parameters.AddWithValue("@userName", user.UserName);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@description", user.Description);

            cmd.ExecuteNonQuery();
        }

        public void DeleteUsers(int id)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = "DELETE FROM Users WHERE user_id = @id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void UpdateUserPhoto(int userId, string base64Photo)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"UPDATE Users SET photo = @photo WHERE user_id = @userId;";

            byte[]? photoBytes = null;
            if (!string.IsNullOrEmpty(base64Photo))
            {
                photoBytes = Convert.FromBase64String(base64Photo);
            }

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@photo", (object?)photoBytes ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void UpdateUserPassword(int userId, string newPasswordPlain)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            var query = @"UPDATE Users SET password = @password WHERE user_id = @userId;";

            string hashedPassword = PasswordHasher.HashPassword(newPasswordPlain);

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@password", hashedPassword);

            cmd.ExecuteNonQuery();
        }

        public void ChangeMainRole(int userId, string role)
        {
            using var conn = _connection.GetConnection();
            conn.Open();

            string query = "UPDATE Users SET main_role = @role WHERE user_id = @userId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@userId", userId);

            cmd.ExecuteNonQuery();
        }
    }
}