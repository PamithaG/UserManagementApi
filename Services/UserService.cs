using UserManagementApi.Models;

namespace UserManagementApi.Services;

/// <summary>
/// Service for managing users
/// </summary>
public class UserService : IUserService
{
    private static List<User> _users = new();
    private static int _nextId = 1;

    /// <summary>
    /// Get all users
    /// </summary>
    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult(_users.Where(u => u.IsActive).AsEnumerable());
    }

    /// <summary>
    /// Get a user by ID
    /// </summary>
    public Task<User?> GetUserByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id && u.IsActive);
        return Task.FromResult(user);
    }

    /// <summary>
    /// Get a user by email
    /// </summary>
    public Task<User?> GetUserByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email == email && u.IsActive);
        return Task.FromResult(user);
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    public Task<User> CreateUserAsync(User user)
    {
        user.Id = _nextId++;
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        _users.Add(user);
        return Task.FromResult(user);
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    public Task<User?> UpdateUserAsync(int id, User user)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == id);
        if (existingUser == null)
            return Task.FromResult<User?>(null);

        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.Email = user.Email;
        existingUser.PhoneNumber = user.PhoneNumber;
        existingUser.Department = user.Department;
        existingUser.IsActive = user.IsActive;
        existingUser.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<User?>(existingUser);
    }

    /// <summary>
    /// Delete a user (soft delete)
    /// </summary>
    public Task<bool> DeleteUserAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
            return Task.FromResult(false);

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }

    /// <summary>
    /// Check if a user exists
    /// </summary>
    public Task<bool> UserExistsAsync(int id)
    {
        return Task.FromResult(_users.Any(u => u.Id == id && u.IsActive));
    }
}
