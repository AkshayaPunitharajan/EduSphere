using Xunit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SchoolApi.Controllers;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Tests;

public class CoursesControllerTests
{
    private readonly Mock<ICourseRepository> _repo = new();          // mocked ADO.NET DAL: no real DB is touched
    private readonly CoursesController _sut;

    public CoursesControllerTests() =>
        _sut = new CoursesController(_repo.Object, NullLogger<CoursesController>.Instance);

    private static Course Sample(int id = 1) => new() { Id = id, Title = "Data Structures", Description = "Trees", Credits = 4 };

    // ---------- READ: valid inputs / expected outputs ----------
    [Fact]
    public async Task GetAll_ReturnsOk_WithAllCourses()
    {
        // Arrange
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { Sample(1), Sample(2) });
        // Act
        var result = await _sut.GetAll();
        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(2, Assert.IsAssignableFrom<IEnumerable<Course>>(ok.Value).Count());
    }

    [Fact]
    public async Task GetAll_NoRows_ReturnsOk_WithEmptyList()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Course>());
        var ok = Assert.IsType<OkObjectResult>(await _sut.GetAll());
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<Course>>(ok.Value));
    }

    [Fact]
    public async Task GetById_Existing_ReturnsOk_WithCourse()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Sample(1));
        var ok = Assert.IsType<OkObjectResult>(await _sut.GetById(1));
        Assert.Equal("Data Structures", Assert.IsType<Course>(ok.Value).Title);
    }

    // ---------- READ: edge cases ----------
    [Fact]
    public async Task GetById_Missing_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);
        Assert.IsType<NotFoundObjectResult>(await _sut.GetById(99));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task GetById_InvalidId_ReturnsBadRequest_AndSkipsDatabase(int id)
    {
        Assert.IsType<BadRequestObjectResult>(await _sut.GetById(id));
        _repo.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    // ---------- CREATE ----------
    [Fact]
    public async Task Create_ValidCourse_ReturnsCreated_WithGeneratedId()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(42);
        var result = await _sut.Create(new Course { Title = "Algorithms", Credits = 3 });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(CoursesController.GetById), created.ActionName);
        Assert.Equal(42, Assert.IsType<Course>(created.Value).Id);
        _repo.Verify(r => r.CreateAsync(It.Is<Course>(c => c.Title == "Algorithms")), Times.Once);
    }

    [Fact]
    public async Task Create_NullBody_ReturnsBadRequest_AndSkipsDatabase()
    {
        Assert.IsType<BadRequestObjectResult>(await _sut.Create(null));
        _repo.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory]
    [InlineData("", 3)]        // empty title
    [InlineData("   ", 3)]     // whitespace title
    [InlineData("Maths", 0)]   // credits too low
    [InlineData("Maths", 11)]  // credits too high
    public async Task Create_InvalidValues_ReturnsBadRequest(string title, int credits)
    {
        var result = await _sut.Create(new Course { Title = title, Credits = credits });
        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    // ---------- UPDATE ----------
    [Fact]
    public async Task Update_Existing_ReturnsNoContent()
    {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await _sut.Update(1, Sample(1)));
    }

    [Fact]
    public async Task Update_Missing_ReturnsNotFound()
    {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(false);
        Assert.IsType<NotFoundObjectResult>(await _sut.Update(7, Sample(7)));
    }

    [Fact]
    public async Task Update_RouteIdDiffersFromBodyId_ReturnsBadRequest()
    {
        Assert.IsType<BadRequestObjectResult>(await _sut.Update(1, Sample(2)));
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Fact]
    public async Task Update_NullBody_ReturnsBadRequest() =>
        Assert.IsType<BadRequestObjectResult>(await _sut.Update(1, null));

    // ---------- DELETE ----------
    [Fact]
    public async Task Delete_Existing_ReturnsNoContent()
    {
        _repo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await _sut.Delete(1));
        _repo.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Delete_Missing_ReturnsNotFound()
    {
        _repo.Setup(r => r.DeleteAsync(5)).ReturnsAsync(false);
        Assert.IsType<NotFoundObjectResult>(await _sut.Delete(5));
    }

    [Fact]
    public async Task Delete_InvalidId_ReturnsBadRequest() =>
        Assert.IsType<BadRequestObjectResult>(await _sut.Delete(-1));

    // ---------- EXCEPTION HANDLING: SqlException -> HTTP 500, no leaked details ----------
    [Fact]
    public async Task GetAll_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.GetAllAsync()).ThrowsAsync(SqlExceptionFactory.Create());
        AssertServerError(await _sut.GetAll());
    }

    [Fact]
    public async Task GetById_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ThrowsAsync(SqlExceptionFactory.Create());
        AssertServerError(await _sut.GetById(1));
    }

    [Fact]
    public async Task Create_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ThrowsAsync(SqlExceptionFactory.Create());
        AssertServerError(await _sut.Create(Sample()));
    }

    [Fact]
    public async Task Update_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ThrowsAsync(SqlExceptionFactory.Create());
        AssertServerError(await _sut.Update(1, Sample(1)));
    }

    [Fact]
    public async Task Delete_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.DeleteAsync(It.IsAny<int>())).ThrowsAsync(SqlExceptionFactory.Create("secret db detail"));
        var obj = Assert.IsType<ObjectResult>(await _sut.Delete(1));
        Assert.Equal(500, obj.StatusCode);
        Assert.DoesNotContain("secret db detail", obj.Value!.ToString());   // internal message must not leak
    }

    private static void AssertServerError(IActionResult result) =>
        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);

    // ---------- ROLE-BASED ACCESS: Student = read only, Teacher = full CRUD ----------
    [Fact]
    public void Controller_RequiresAuthentication_ForEveryAction() =>
        Assert.NotEmpty(typeof(CoursesController).GetCustomAttributes(typeof(AuthorizeAttribute), true));

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_AreNotRestrictedToTeacher(string action)
    {
        var attrs = typeof(CoursesController).GetMethod(action)!
            .GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>();
        Assert.DoesNotContain(attrs, a => !string.IsNullOrEmpty(a.Roles));   // Students may read
    }

    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_RequireTeacherRole(string action)
    {
        var attr = typeof(CoursesController).GetMethod(action)!
            .GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>().Single();
        Assert.Equal("Teacher", attr.Roles);                                  // Students get 403
    }
}
