using Dapper;
using PostManagement.Application.Interfaces.Repositories;
using PostManagement.Domain.Entities;
using PostManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PostRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IEnumerable<Post>> GetAllAsync()
    {
        const string sql = @"SELECT p.""Id"", p.""Title"", p.""Content"", p.""AuthorId"", p.""CreatedAt"", p.""UpdatedAt"",
                                     u.""Username"" AS ""AuthorUsername""
                              FROM ""Posts"" p
                              INNER JOIN ""Users"" u ON u.""Id"" = p.""AuthorId""
                              ORDER BY p.""CreatedAt"" DESC";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Post>(sql);
    }

    public async Task<Post?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT p.""Id"", p.""Title"", p.""Content"", p.""AuthorId"", p.""CreatedAt"", p.""UpdatedAt"",
                                     u.""Username"" AS ""AuthorUsername""
                              FROM ""Posts"" p
                              INNER JOIN ""Users"" u ON u.""Id"" = p.""AuthorId""
                              WHERE p.""Id"" = @Id";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Post>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Post post)
    {
        const string sql = @"INSERT INTO ""Posts"" (""Title"", ""Content"", ""AuthorId"", ""CreatedAt"")
                              VALUES (@Title, @Content, @AuthorId, @CreatedAt)
                              RETURNING ""Id""";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, post);
    }

    public async Task<bool> UpdateAsync(Post post)
    {
        const string sql = @"UPDATE ""Posts""
                              SET ""Title"" = @Title, ""Content"" = @Content, ""UpdatedAt"" = @UpdatedAt
                              WHERE ""Id"" = @Id";
        using var connection = _connectionFactory.CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, post);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"DELETE FROM ""Posts"" WHERE ""Id"" = @Id";
        using var connection = _connectionFactory.CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}