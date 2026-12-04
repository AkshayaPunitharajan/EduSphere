using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
namespace SchoolApi.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class CategoriesController(IConfiguration config) : ControllerBase {
    private SqlConnection Connection()=>new(config.GetConnectionString("DefaultConnection"));
    public record CategoryRequest([Required,StringLength(100)] string Name);
    [HttpGet] public async Task<IActionResult> Get() {
        await using var c=Connection(); await c.OpenAsync(); await using var cmd=new SqlCommand("SELECT a.Id,a.Name,COUNT(b.Id) FROM Categories a LEFT JOIN Courses b ON b.CategoryId=a.Id GROUP BY a.Id,a.Name ORDER BY a.Name",c); await using var r=await cmd.ExecuteReaderAsync(); var rows=new List<object>(); while(await r.ReadAsync()) rows.Add(new {id=r.GetInt32(0),name=r.GetString(1),courseCount=r.GetInt32(2)}); return Ok(rows);
    }
    [HttpPost, Authorize(Roles="Teacher")] public Task<IActionResult> Create(CategoryRequest request)=>Write(null,request);
    [HttpPut("{id:int}"), Authorize(Roles="Teacher")] public Task<IActionResult> Update(int id,CategoryRequest request)=>Write(id,request);
    private async Task<IActionResult> Write(int? id,CategoryRequest request) {
        if(string.IsNullOrWhiteSpace(request.Name)) return BadRequest(new {message="Name is required."});
        await using var c=Connection(); await c.OpenAsync(); await using var cmd=new SqlCommand(id.HasValue?"UPDATE Categories SET Name=@name WHERE Id=@id":"INSERT INTO Categories(Name) VALUES(@name)",c); cmd.Parameters.AddWithValue("@name",request.Name.Trim()); if(id.HasValue) cmd.Parameters.AddWithValue("@id",id.Value);
        try { if(await cmd.ExecuteNonQueryAsync()==0) return NotFound(); return NoContent(); } catch(SqlException e) when(e.Number is 2601 or 2627) { return Conflict(new {message="Category already exists."}); }
    }
    [HttpDelete("{id:int}"), Authorize(Roles="Teacher")] public async Task<IActionResult> Delete(int id) {
        await using var c=Connection(); await c.OpenAsync(); await using var cmd=new SqlCommand("DELETE FROM Categories WHERE Id=@id",c); cmd.Parameters.AddWithValue("@id",id); try { if(await cmd.ExecuteNonQueryAsync()==0) return NotFound(); return NoContent(); } catch(SqlException e) when(e.Number==547) { return Conflict(new {message="Reassign courses before deleting this category."}); }
    }
}
