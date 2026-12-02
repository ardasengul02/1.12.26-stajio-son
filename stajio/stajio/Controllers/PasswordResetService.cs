using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using stajio.Data;

namespace stajio.Controllers
{
    public sealed class PasswordResetService
    {
        private const int CodeLifetimeMinutes = 10;
        private const int RequestCooldownSeconds = 60;
        private const int MaxAttempts = 5;
        private const int HashIterations = 120000;

        public bool SendCode(string email)
        {
            var smtp = ReadSmtpSettings();
            string normalizedEmail = email.Trim().ToLowerInvariant();
            EnsureSchema();

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            int userId;
            using (var findUser = new MySqlCommand("SELECT UserID FROM users WHERE Email = @email LIMIT 1", connection))
            {
                findUser.Parameters.AddWithValue("@email", normalizedEmail);
                object? result = findUser.ExecuteScalar();
                if (result == null || result == DBNull.Value) return false;
                userId = Convert.ToInt32(result);
            }

            using (var cooldown = new MySqlCommand(
                "SELECT COUNT(*) FROM password_reset_codes WHERE UserID = @userId AND CreatedAt > DATE_SUB(NOW(), INTERVAL 60 SECOND)", connection))
            {
                cooldown.Parameters.AddWithValue("@userId", userId);
                if (Convert.ToInt32(cooldown.ExecuteScalar()) > 0) return false;
            }

            string code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] codeHash = HashCode(code, salt);
            using (var saveCode = new MySqlCommand(@"
INSERT INTO password_reset_codes (UserID, Salt, CodeHash, CreatedAt, ExpiresAt, FailedAttempts)
VALUES (@userId, @salt, @codeHash, NOW(), DATE_ADD(NOW(), INTERVAL 10 MINUTE), 0)
ON DUPLICATE KEY UPDATE Salt = @salt, CodeHash = @codeHash,
    CreatedAt = NOW(), ExpiresAt = DATE_ADD(NOW(), INTERVAL 10 MINUTE), FailedAttempts = 0", connection))
            {
                saveCode.Parameters.AddWithValue("@userId", userId);
                saveCode.Parameters.AddWithValue("@salt", salt);
                saveCode.Parameters.AddWithValue("@codeHash", codeHash);
                saveCode.ExecuteNonQuery();
            }

            try
            {
                using var mail = new MailMessage(smtp.From, normalizedEmail)
                {
                    Subject = "Stajio şifre sıfırlama kodun",
                    Body = $"Stajio hesabın için şifre sıfırlama kodu: {code}\n\n" +
                           $"Bu kod {CodeLifetimeMinutes} dakika geçerlidir. Kod talebini sen yapmadıysan bu e-postayı yok sayabilirsin.",
                    IsBodyHtml = false
                };
                using var client = new SmtpClient(smtp.Host, smtp.Port)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(smtp.Username, smtp.Password),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 15000
                };
                client.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                using var removeCode = new MySqlCommand(
                    "DELETE FROM password_reset_codes WHERE UserID = @userId AND CodeHash = @codeHash", connection);
                removeCode.Parameters.AddWithValue("@userId", userId);
                removeCode.Parameters.AddWithValue("@codeHash", codeHash);
                removeCode.ExecuteNonQuery();
                throw new InvalidOperationException("E-posta gönderilemedi. SMTP ayarlarını kontrol et. " + ex.Message, ex);
            }
        }

        public bool ResetPassword(string email, string code, string newPassword)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            int userId;
            using (var findUser = new MySqlCommand("SELECT UserID FROM users WHERE Email = @email LIMIT 1", connection, transaction))
            {
                findUser.Parameters.AddWithValue("@email", normalizedEmail);
                object? result = findUser.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    transaction.Commit();
                    return false;
                }
                userId = Convert.ToInt32(result);
            }

            byte[] salt;
            byte[] savedHash;
            DateTime expiresAt;
            int failedAttempts;
            using (var readCode = new MySqlCommand(
                "SELECT Salt, CodeHash, ExpiresAt, FailedAttempts FROM password_reset_codes WHERE UserID = @userId FOR UPDATE", connection, transaction))
            {
                readCode.Parameters.AddWithValue("@userId", userId);
                using var reader = readCode.ExecuteReader();
                if (!reader.Read())
                {
                    transaction.Commit();
                    return false;
                }
                salt = (byte[])reader["Salt"];
                savedHash = (byte[])reader["CodeHash"];
                expiresAt = reader.GetDateTime("ExpiresAt");
                failedAttempts = reader.GetInt32("FailedAttempts");
            }

            if (expiresAt <= DateTime.Now || failedAttempts >= MaxAttempts)
            {
                DeleteCode(connection, transaction, userId);
                transaction.Commit();
                return false;
            }

            byte[] enteredHash = HashCode(code.Trim(), salt);
            if (!CryptographicOperations.FixedTimeEquals(savedHash, enteredHash))
            {
                if (failedAttempts + 1 >= MaxAttempts)
                    DeleteCode(connection, transaction, userId);
                else
                {
                    using var countAttempt = new MySqlCommand(
                        "UPDATE password_reset_codes SET FailedAttempts = FailedAttempts + 1 WHERE UserID = @userId", connection, transaction);
                    countAttempt.Parameters.AddWithValue("@userId", userId);
                    countAttempt.ExecuteNonQuery();
                }
                transaction.Commit();
                return false;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            using (var updatePassword = new MySqlCommand(
                "UPDATE users SET PasswordHash = @passwordHash WHERE UserID = @userId", connection, transaction))
            {
                updatePassword.Parameters.AddWithValue("@passwordHash", passwordHash);
                updatePassword.Parameters.AddWithValue("@userId", userId);
                updatePassword.ExecuteNonQuery();
            }
            DeleteCode(connection, transaction, userId);
            transaction.Commit();
            return true;
        }

        private static void EnsureSchema()
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
CREATE TABLE IF NOT EXISTS password_reset_codes (
    UserID INT NOT NULL,
    Salt BINARY(16) NOT NULL,
    CodeHash BINARY(32) NOT NULL,
    CreatedAt DATETIME NOT NULL,
    ExpiresAt DATETIME NOT NULL,
    FailedAttempts TINYINT UNSIGNED NOT NULL DEFAULT 0,
    PRIMARY KEY (UserID),
    CONSTRAINT fk_password_reset_user FOREIGN KEY (UserID)
        REFERENCES users (UserID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci", connection);
            command.ExecuteNonQuery();
        }

        private static void DeleteCode(MySqlConnection connection, MySqlTransaction transaction, int userId)
        {
            using var command = new MySqlCommand("DELETE FROM password_reset_codes WHERE UserID = @userId", connection, transaction);
            command.Parameters.AddWithValue("@userId", userId);
            command.ExecuteNonQuery();
        }

        private static byte[] HashCode(string code, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(code, salt, HashIterations, HashAlgorithmName.SHA256, 32);

        private static SmtpSettings ReadSmtpSettings()
        {
            string? host = Environment.GetEnvironmentVariable("STAJIO_SMTP_HOST");
            string? username = Environment.GetEnvironmentVariable("STAJIO_SMTP_USER");
            string? password = Environment.GetEnvironmentVariable("STAJIO_SMTP_PASSWORD");
            string? from = Environment.GetEnvironmentVariable("STAJIO_SMTP_FROM");
            string portValue = Environment.GetEnvironmentVariable("STAJIO_SMTP_PORT") ?? "587";
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from) ||
                !int.TryParse(portValue, out int port))
            {
                throw new InvalidOperationException(
                    "E-posta gönderimi için STAJIO_SMTP_HOST, STAJIO_SMTP_PORT, STAJIO_SMTP_USER, STAJIO_SMTP_PASSWORD ve STAJIO_SMTP_FROM ortam değişkenlerini ayarla.");
            }
            return new SmtpSettings(host, port, username, password, from);
        }

        private sealed record SmtpSettings(string Host, int Port, string Username, string Password, string From);
    }
}
