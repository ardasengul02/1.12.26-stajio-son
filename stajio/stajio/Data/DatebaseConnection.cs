using MySql.Data.MySqlClient;

namespace stajio.Data
{
    public class DatabaseConnection
    {
        public static MySqlConnection GetConnection()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = Environment.GetEnvironmentVariable("STAJIO_DB_SERVER") ?? "localhost",
                Port = uint.TryParse(Environment.GetEnvironmentVariable("STAJIO_DB_PORT"), out var port) ? port : 3306,
                Database = Environment.GetEnvironmentVariable("STAJIO_DB_NAME") ?? "stajio",
                UserID = Environment.GetEnvironmentVariable("STAJIO_DB_USER") ?? "root",
                Password = Environment.GetEnvironmentVariable("STAJIO_DB_PASSWORD") ?? string.Empty
            };

            return new MySqlConnection(builder.ConnectionString);
        }
    }
}
