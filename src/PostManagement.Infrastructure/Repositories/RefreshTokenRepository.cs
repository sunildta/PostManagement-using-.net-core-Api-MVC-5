using Dapper;
using PostManagement.Domain.Entities;
using PostManagement.Infrastructure.Persistence;
using PostManagement.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    // Implement the methods for managing refresh tokens in the database
    public RefreshTokenRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        const string sql = @"SELECT ""Id"", ""UserId"", ""Token"", ""ExpiresAt"", ""CreatedAt"", ""RevokedAt"", ""ReplacedByToken""
                              FROM ""RefreshTokens""
                              WHERE ""Token"" = @Token";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(sql, new { Token = token });
    }

    public async Task<int> CreateAsync(RefreshToken refreshToken)
    {
        const string sql = @"INSERT INTO ""RefreshTokens"" (""UserId"", ""Token"", ""ExpiresAt"", ""CreatedAt"", ""RevokedAt"", ""ReplacedByToken"")
                              VALUES (@UserId, @Token, @ExpiresAt, @CreatedAt, @RevokedAt, @ReplacedByToken)
                              RETURNING ""Id""";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, refreshToken);
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        const string sql = @"UPDATE ""RefreshTokens""
                              SET ""RevokedAt"" = @RevokedAt, ""ReplacedByToken"" = @ReplacedByToken
                              WHERE ""Id"" = @Id";
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, refreshToken);
    }

    public async Task RevokeAllActiveTokensForUserAsync(int userId)
    {
        const string sql = @"UPDATE ""RefreshTokens""
                              SET ""RevokedAt"" = (NOW() AT TIME ZONE 'UTC')
                              WHERE ""UserId"" = @UserId AND ""RevokedAt"" IS NULL AND ""ExpiresAt"" > (NOW() AT TIME ZONE 'UTC')";
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, new { UserId = userId });
    }
}