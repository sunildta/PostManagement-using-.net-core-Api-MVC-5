using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Domain.Entities;

/// <summary>
/// Represents an application user. PasswordHash stores a BCrypt hash - the plain
/// password is never persisted or logged anywhere in the system.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>"User" or "Admin". Kept as a string in the DB for simplicity/readability.</summary>
    public string Role { get; set; } = "User";

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

