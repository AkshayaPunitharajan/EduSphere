using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]                                   // any logged-in user (Student or Teacher) can read
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(ICourseRepository repo, ILogger<CoursesController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try { return Ok(await _repo.GetAllAsync()); }
        catch (SqlException ex) { return DbError(ex); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be a positive number." });
        try
        {
            var course = await _repo.GetByIdAsync(id);
            return course is null ? NotFound(new { message = $"Course {id} not found." }) : Ok(course);
        }
        catch (SqlException ex) { return DbError(ex); }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Create([FromBody] Course? course)
    {
        var error = Validate(course);
        if (error != null) return BadRequest(new { message = error });
        try
        {
            course!.Id = await _repo.CreateAsync(course);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }
        catch (SqlException ex) { return DbError(ex); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(int id, [FromBody] Course? course)
    {
        var error = Validate(course);
        if (error != null) return BadRequest(new { message = error });
        if (id != course!.Id) return BadRequest(new { message = "Route id and body id do not match." });
        try
        {
            return await _repo.UpdateAsync(course) ? NoContent() : NotFound(new { message = $"Course {id} not found." });
        }
        catch (SqlException ex) { return DbError(ex); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be a positive number." });
        try
        {
            return await _repo.DeleteAsync(id) ? NoContent() : NotFound(new { message = $"Course {id} not found." });
        }
        catch (SqlException ex) { return DbError(ex); }
    }

    private static string? Validate(Course? c)
    {
        if (c is null) return "Request body is required.";
        if (string.IsNullOrWhiteSpace(c.Title)) return "Title is required.";
        if (c.Credits < 1 || c.Credits > 10) return "Credits must be between 1 and 10.";
        return null;
    }

    private ObjectResult DbError(SqlException ex)
    {
        _logger.LogError(ex, "Database error");
        return StatusCode(StatusCodes.Status500InternalServerError, new { message = "A database error occurred." });
    }
}
