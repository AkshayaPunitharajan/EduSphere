using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolApi.Data;
using System.ComponentModel.DataAnnotations;
namespace SchoolApi.Controllers;

[ApiController, Authorize, Route("api/[controller]")]
public class WorkspaceController(IConfiguration config) : ControllerBase
{
    private SqlConnection Connection() => new(config.GetConnectionString("DefaultConnection"));
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);
    public record Announcement([Required, StringLength(150)] string Title, [Required, StringLength(2000)] string Body);
    public record Profile([Required, StringLength(100)] string Name, DateTime DateOfBirth);
    public record Password([Required] string CurrentPassword, [Required, StringLength(128, MinimumLength=8)] string NewPassword);
    public record Progress([Required, Range(0,100)] int? Value);

    [HttpGet("announcements")]
    public async Task<IActionResult> Announcements() {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT a.Id,a.Title,a.Body,a.CreatedAt,u.Name,a.AuthorId FROM dbo.Announcements a JOIN dbo.Users u ON u.Id=a.AuthorId ORDER BY a.CreatedAt DESC,a.Id DESC",c);
        await using var r=await cmd.ExecuteReaderAsync(); var rows=new List<object>();
        while(await r.ReadAsync()) rows.Add(new {id=r.GetInt32(0),title=r.GetString(1),body=r.GetString(2),createdAt=r.GetDateTime(3),author=r.GetString(4),canDelete=r.GetInt32(5)==UserId && User.IsInRole("Teacher")});
        return Ok(rows);
    }
    [HttpPost("announcements"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> Publish(Announcement dto) {
        if(string.IsNullOrWhiteSpace(dto.Title)||string.IsNullOrWhiteSpace(dto.Body)) return BadRequest(new {message="Title and message are required."});
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("INSERT dbo.Announcements(Title,Body,AuthorId) OUTPUT INSERTED.Id VALUES(@title,@body,@id)",c);
        cmd.Parameters.AddWithValue("@title",dto.Title.Trim()); cmd.Parameters.AddWithValue("@body",dto.Body.Trim()); cmd.Parameters.AddWithValue("@id",UserId);
        return StatusCode(201,new {id=await cmd.ExecuteScalarAsync()});
    }
    [HttpDelete("announcements/{id:int}"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> Delete(int id) {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("DELETE dbo.Announcements WHERE Id=@id AND AuthorId=@author",c);
        cmd.Parameters.AddWithValue("@id",id); cmd.Parameters.AddWithValue("@author",UserId);
        if(await cmd.ExecuteNonQueryAsync()==0) return NotFound(); return NoContent();
    }
    [HttpPut("progress/{courseId:int}/{studentId:int}"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> UpdateProgress(int courseId,int studentId,Progress dto) {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("UPDATE dbo.Enrollments SET Progress=@p WHERE CourseId=@c AND StudentId=@s",c);
        cmd.Parameters.AddWithValue("@p",dto.Value!.Value); cmd.Parameters.AddWithValue("@c",courseId); cmd.Parameters.AddWithValue("@s",studentId);
        if(await cmd.ExecuteNonQueryAsync()==0) return NotFound(); return NoContent();
    }
    [HttpGet("analytics")]
    public async Task<IActionResult> Analytics() {
        bool teacher=User.IsInRole("Teacher");
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT (SELECT COUNT(*) FROM dbo.Courses), (SELECT COUNT(*) FROM dbo.Categories), COUNT(*), COUNT(CASE WHEN Progress=100 THEN 1 END), COALESCE(AVG(CAST(Progress AS float)),0), (SELECT COUNT(*) FROM dbo.Users WHERE Designation='Student') FROM dbo.Enrollments WHERE @teacher=1 OR StudentId=@id",c);
        cmd.Parameters.AddWithValue("@teacher",teacher); cmd.Parameters.AddWithValue("@id",UserId);
        await using var r=await cmd.ExecuteReaderAsync(); await r.ReadAsync();
        var totals=new {courses=r.GetInt32(0),categories=r.GetInt32(1),enrollments=r.GetInt32(2),completed=r.GetInt32(3),averageProgress=Math.Round(r.GetDouble(4),1),students=teacher?(int?)r.GetInt32(5):null};
        await r.CloseAsync();
        cmd.CommandText="SELECT c.Title,COUNT(e.Id),COALESCE(AVG(CAST(e.Progress AS float)),0) FROM dbo.Courses c LEFT JOIN dbo.Enrollments e ON c.Id=e.CourseId AND (@teacher=1 OR e.StudentId=@id) GROUP BY c.Id,c.Title HAVING @teacher=1 OR COUNT(e.Id)>0 ORDER BY c.Title";
        await using var rows=await cmd.ExecuteReaderAsync(); var courses=new List<object>();
        while(await rows.ReadAsync()) courses.Add(new {title=rows.GetString(0),enrollments=rows.GetInt32(1),averageProgress=Math.Round(rows.GetDouble(2),1)});
        return Ok(new {totals,courses});
    }
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile() {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT Name,Email,DateOfBirth,Designation FROM dbo.Users WHERE Id=@id",c); cmd.Parameters.AddWithValue("@id",UserId);
        await using var r=await cmd.ExecuteReaderAsync(); if(!await r.ReadAsync()) return NotFound();
        return Ok(new {name=r.GetString(0),email=r.GetString(1),dateOfBirth=r.GetDateTime(2).ToString("yyyy-MM-dd"),role=r.GetString(3)});
    }
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(Profile dto) {
        if(string.IsNullOrWhiteSpace(dto.Name)||dto.DateOfBirth.Date>=DateTime.Today||dto.DateOfBirth.Year<1900) return BadRequest(new {message="Enter a valid name and date of birth."});
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("UPDATE dbo.Users SET Name=@name,DateOfBirth=@dob WHERE Id=@id",c);
        cmd.Parameters.AddWithValue("@name",dto.Name.Trim()); cmd.Parameters.AddWithValue("@dob",dto.DateOfBirth.Date); cmd.Parameters.AddWithValue("@id",UserId);
        if(await cmd.ExecuteNonQueryAsync()==0) return NotFound(); return Ok(new {name=dto.Name.Trim()});
    }
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(Password dto) {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE Id=@id",c); cmd.Parameters.AddWithValue("@id",UserId);
        var hash=await cmd.ExecuteScalarAsync() as string;
        if(hash is null) return NotFound();
        if(!PasswordHasher.Verify(dto.CurrentPassword,hash)) return BadRequest(new {message="Current password is incorrect."});
        cmd.CommandText="UPDATE dbo.Users SET PasswordHash=@new WHERE Id=@id AND PasswordHash=@old";
        cmd.Parameters.AddWithValue("@new",PasswordHasher.Hash(dto.NewPassword)); cmd.Parameters.AddWithValue("@old",hash);
        if(await cmd.ExecuteNonQueryAsync()==0) return Conflict(new {message="Password changed concurrently. Try again."}); return NoContent();
    }
}
