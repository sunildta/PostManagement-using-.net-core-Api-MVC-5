using PostManagement.Application.Interfaces.Repositories;
using PostManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PostManagement.Domain.Entities;
using Dapper;


namespace PostManagement.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT ""Id"", ""Username"", ""Email"", ""PasswordHash"", ""Role"", ""IsActive"", ""CreatedAt""
                             FROM ""Users""
                             WHERE ""Id"" = @Id";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
    }
    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = @"SELECT ""Id"", ""Username"", ""Email"", ""PasswordHash"", ""Role"", ""IsActive"", ""CreatedAt""
                             FROM ""Users""
                             WHERE ""Username"" = @Username";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"SELECT ""Id"", ""Username"", ""Email"", ""PasswordHash"", ""Role"", ""IsActive"", ""CreatedAt""
                             FROM ""Users""
                             WHERE ""Email"" = @Email";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
    {
        const string sql = @"SELECT ""Id"", ""Username"", ""Email"", ""PasswordHash"", ""Role"", ""IsActive"", ""CreatedAt""
                             FROM ""Users""
                             WHERE ""Username"" = @UsernameOrEmail OR ""Email"" = @UsernameOrEmail";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { UsernameOrEmail = usernameOrEmail });
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"INSERT INTO ""Users"" (""Username"", ""Email"", ""PasswordHash"", ""Role"", ""IsActive"", ""CreatedAt"")
                             VALUES (@Username, @Email, @PasswordHash, @Role, @IsActive, @CreatedAt)
                             RETURNING ""Id"";";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, user);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        const string sql = @"SELECT COUNT(1) FROM ""Users"" WHERE ""Username"" = @Username";
        using var connection = _connectionFactory.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Username = username });
        return count > 0;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string sql = @"SELECT COUNT(1) FROM ""Users"" WHERE ""Email"" = @Email";
        using var connection = _connectionFactory.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
        return count > 0;
    }
}