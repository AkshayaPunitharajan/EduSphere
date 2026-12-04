using Microsoft.Data.SqlClient;
using SchoolApi.Models;

namespace SchoolApi.Data;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = "SELECT Id, Name, DateOfBirth, Designation, Email, PasswordHash FROM Users WHERE Email = @Email";
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", email);
        await conn.OpenAsync();
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new User
        {
            Id = r.GetInt32(0), Name = r.GetString(1), DateOfBirth = r.GetDateTime(2),
            Designation = r.GetString(3), Email = r.GetString(4), PasswordHash = r.GetString(5)
        };
    }

    public async Task<int> CreateAsync(User u)
    {
        const string sql = @"INSERT INTO Users (Name, DateOfBirth, Designation, Email, PasswordHash)
                             OUTPUT INSERTED.Id VALUES (@Name, @Dob, @Designation, @Email, @Hash)";
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", u.Name);
        cmd.Parameters.AddWithValue("@Dob", u.DateOfBirth.Date);
        cmd.Parameters.AddWithValue("@Designation", u.Designation);
        cmd.Parameters.AddWithValue("@Email", u.Email);
        cmd.Parameters.AddWithValue("@Hash", u.PasswordHash);
        await conn.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync())!;
    }
}
