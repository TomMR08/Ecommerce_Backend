using Ecommerce.Domain.Entities;

using Ecommerce.Domain.Interfaces;

using Ecommerce.Infrastructure.Persistence.Context;

using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repositories;

public class UserRepository : IUserRepository

{

    private readonly EcommerceDbContext _context;

    public UserRepository(EcommerceDbContext context)

    {

        _context = context;

    }

    public async Task<User?> GetByEmailAsync(string email)

    {

        return await _context.Users

            .FirstOrDefaultAsync(x => x.Email == email);

    }

    public async Task<User> AddAsync(User user)

    {

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;

    }

}
