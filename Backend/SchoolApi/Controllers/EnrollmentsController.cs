using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace SchoolApi.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class EnrollmentsController(IConfiguration config) : ControllerBase
{
    private SqlConnection Connection() => new(config.GetConnectionString("DefaultConnection"));
    private int StudentId => int.Parse(User.FindFirst("sub")!.Value);
    public record EnrollmentRequest(int CourseId);
    [HttpPost, Authorize(Roles="Student")]
    public async Task<IActionResult> Enroll(EnrollmentRequest request) {
        await using var c = Connection(); await c.OpenAsync();
        await using var cmd = new SqlCommand("INSERT INTO Enrollments(StudentId,CourseId,EnrolledAt,Progress) OUTPUT INSERTED.Id SELECT @s,@c,SYSUTCDATETIME(),0 WHERE NOT EXISTS (SELECT 1 FROM Enrollments WITH (UPDLOCK,HOLDLOCK) WHERE StudentId=@s AND CourseId=@c)",c);
        cmd.Parameters.AddWithValue("@s",StudentId); cmd.Parameters.AddWithValue("@c",request.CourseId);
        try { var id=await cmd.ExecuteScalarAsync(); if(id is null) return Conflict(new {message="Already enrolled."}); return StatusCode(201,new {id,message="Enrollment successful."}); }
        catch(SqlException e) when(e.Number is 2601 or 2627) { return Conflict(new {message="Already enrolled."}); }
        catch(SqlException e) when(e.Number==547) { return BadRequest(new {message="Invalid course."}); }
    }
    [HttpGet("my"), Authorize(Roles="Student")]
    public async Task<IActionResult> My() {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT e.Id,c.Id,c.Title,c.Description,c.Credits,e.Progress,e.EnrolledAt FROM Enrollments e JOIN Courses c ON c.Id=e.CourseId WHERE e.StudentId=@id ORDER BY e.EnrolledAt DESC",c);
        cmd.Parameters.AddWithValue("@id",StudentId); await using var r=await cmd.ExecuteReaderAsync(); var rows=new List<object>();
        while(await r.ReadAsync()) rows.Add(new {enrollmentId=r.GetInt32(0),courseId=r.GetInt32(1),title=r.GetString(2),description=r.IsDBNull(3)?null:r.GetString(3),credits=r.GetInt32(4),progress=r.GetInt32(5),enrolledAt=r.GetDateTime(6)}); return Ok(rows);
    }
    [HttpGet("course/{courseId:int}"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> Students(int courseId) {
        await using var c=Connection(); await c.OpenAsync();
        await using var cmd=new SqlCommand("SELECT u.Id,u.Name,u.Email,e.Progress,e.EnrolledAt FROM Enrollments e JOIN Users u ON u.Id=e.StudentId WHERE e.CourseId=@id ORDER BY u.Name",c);
        cmd.Parameters.AddWithValue("@id",courseId); await using var r=await cmd.ExecuteReaderAsync(); var rows=new List<object>();
        while(await r.ReadAsync()) rows.Add(new {studentId=r.GetInt32(0),name=r.GetString(1),email=r.GetString(2),progress=r.GetInt32(3),enrolledAt=r.GetDateTime(4)}); return Ok(rows);
    }
}
