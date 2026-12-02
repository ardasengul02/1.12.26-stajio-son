using MySql.Data.MySqlClient;
using stajio.Data;

namespace stajio.Controllers
{
    public static class DemoUserStore
    {
        public static bool Register(string displayName, string email, string password, string userType)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(
                "INSERT INTO users (Email, PasswordHash, UserType, CreatedAt, Username) " +
                "VALUES (@email, @passwordHash, @userType, NOW(), @username)", connection);
            command.Parameters.AddWithValue("@email", normalizedEmail);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            command.Parameters.AddWithValue("@userType", userType);
            command.Parameters.AddWithValue("@username", displayName.Trim());
            try
            {
                command.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return false;
            }
        }

        public static (int UserId, string UserType, string Username)? Login(string email, string password)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(
                "SELECT UserID, PasswordHash, UserType, Username FROM users WHERE Email = @email LIMIT 1", connection);
            command.Parameters.AddWithValue("@email", email.Trim().ToLowerInvariant());
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            string passwordHash = reader.GetString("PasswordHash");
            if (!BCrypt.Net.BCrypt.Verify(password, passwordHash)) return null;
            return (reader.GetInt32("UserID"), reader.GetString("UserType"), reader.GetString("Username"));
        }
    }
}
