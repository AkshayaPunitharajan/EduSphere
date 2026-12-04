using SchoolApi.Models;

namespace SchoolApi.Data;

public interface ICourseRepository
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<int> CreateAsync(Course course);      // returns new Id
    Task<bool> UpdateAsync(Course course);     // false when no row matched
    Task<bool> DeleteAsync(int id);            // false when no row matched
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User user);
}
