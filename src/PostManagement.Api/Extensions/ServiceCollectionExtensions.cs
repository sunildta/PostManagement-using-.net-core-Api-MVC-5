using FluentValidation;
using PostManagement.Application.Interfaces.Repositories;
using PostManagement.Application.Interfaces.Services;
using PostManagement.Application.Services;
using PostManagement.Application.Validators;
using PostManagement.Infrastructure.Persistence;
using PostManagement.Infrastructure.Repositories;
using PostManagement.Infrastructure.Services;

namespace PostManagement.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary> Wiresup application layer: sevices + fluentvalidation</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPostService, PostService>();
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        return services;
    }
    /// <summary>Wires up the Infrastructure layer: Dapper connection factory, repositories, JWT token service.</summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings: DefaultConnection is missing from configuration.");


        // Singleton is fine here: SqlConnectionFactory just stores a string and opens a
        // NEW NpgsqlConnection per call - it doesn't hold any per-request state itself.
        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPostRepository, PostRepository>();

        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}



