using Ecommerce.Domain.Interfaces;
using Ecommerce.Infrastructure.Persistence.Context;
using Ecommerce.Infrastructure.Repositories;
using Ecommerce.Infrastructure.Security;
using Ecommerce.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<EcommerceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();

        services.AddScoped<JwtTokenGenerator>();
        services.AddScoped<PasswordHasher>();

        services.AddScoped<DateTimeService>();
        services.AddScoped<OrderCodeGeneratorService>();
        services.AddScoped<AuditService>();

        return services;
    }
}