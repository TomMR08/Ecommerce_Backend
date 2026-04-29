using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Persistence.Context;

namespace Ecommerce.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(EcommerceDbContext context)
    {
        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new Role { Name = "Admin", Description = "System Administrator" },
                new Role { Name = "Customer", Description = "Customer Role" }
            );

            await context.SaveChangesAsync();
        }
    }
}