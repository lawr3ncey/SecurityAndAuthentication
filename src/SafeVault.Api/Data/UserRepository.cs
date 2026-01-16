using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace SafeVault.Api.Data
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Securely retrieves user info by username using parameterized query
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            const string query = "SELECT UserID, Username, Email FROM Users WHERE Username = @Username";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserID = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Email = reader.GetString(2)
                };
            }
            return null;
        }
    }

    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
