using UserManagementApi.Models;

namespace UserManagementApi.Services;

/// <summary>
/// Interface for user management service
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Get all users
    /// </summary>
    Task<IEnumerable<User>> GetAllUsersAsync();

    /// <summary>
    /// Get a user by ID
    /// </summary>
    Task<User?> GetUserByIdAsync(int id);

    /// <summary>
    /// Get a user by email
    /// </summary>
    Task<User?> GetUserByEmailAsync(string email);

    /// <summary>
    /// Create a new user
    /// </summary>
    Task<User> CreateUserAsync(User user);

    /// <summary>
    /// Update an existing user
    /// </summary>
    Task<User?> UpdateUserAsync(int id, User user);

    /// <summary>
    /// Delete a user
    /// </summary>
    Task<bool> DeleteUserAsync(int id);

    /// <summary>
    /// Check if a user exists
    /// </summary>
    Task<bool> UserExistsAsync(int id);
}
