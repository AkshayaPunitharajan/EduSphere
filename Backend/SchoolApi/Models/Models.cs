using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    [Range(1, 10)] public int Credits { get; set; }
    public int? CategoryId { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = "Student";   // Teacher | Student
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public record RegisterDto(string Name, DateTime DateOfBirth, string Designation, string Email, string Password);
public record LoginDto(string Email, string Password);
public record LoginResponse(string Token, string Name, string Role, DateTime ExpiresAt);
