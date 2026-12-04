using Microsoft.Data.SqlClient;
using SchoolApi.Models;

namespace SchoolApi.Data;

/// <summary>Pure ADO.NET DAL: SqlConnection + SqlCommand + SqlDataReader, parameterized queries only.</summary>
public class CourseRepository : ICourseRepository
{
    private readonly string _connectionString;

    public CourseRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        var list = new List<Course>();
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("SELECT Id, Title, Description, Credits, CategoryId FROM Courses ORDER BY Id", conn);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(Map(reader));
        return list;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("SELECT Id, Title, Description, Credits, CategoryId FROM Courses WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(Course c)
    {
        const string sql = @"INSERT INTO Courses (Title, Description, Credits, CategoryId)
                             OUTPUT INSERTED.Id VALUES (@Title, @Description, @Credits, @CategoryId)";
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(sql, conn);
        AddParams(cmd, c);
        await conn.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(Course c)
    {
        const string sql = "UPDATE Courses SET Title=@Title, Description=@Description, Credits=@Credits, CategoryId=@CategoryId WHERE Id=@Id";
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(sql, conn);
        AddParams(cmd, c);
        cmd.Parameters.AddWithValue("@Id", c.Id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("DELETE FROM Courses WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParams(SqlCommand cmd, Course c)
    {
        cmd.Parameters.AddWithValue("@Title", c.Title);
        cmd.Parameters.AddWithValue("@Description", (object?)c.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Credits", c.Credits);
        cmd.Parameters.AddWithValue("@CategoryId", (object?)c.CategoryId ?? DBNull.Value);
    }

    private static Course Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Title = r.GetString(1),
        Description = r.IsDBNull(2) ? null : r.GetString(2),
        Credits = r.GetInt32(3),
        CategoryId = r.IsDBNull(4) ? null : r.GetInt32(4)
    };
}
