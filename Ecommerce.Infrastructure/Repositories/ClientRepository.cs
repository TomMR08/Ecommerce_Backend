using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using Ecommerce.Infrastructure.Persistence.Context;

namespace Ecommerce.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly EcommerceDbContext _context;

    public ClientRepository(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Client?> GetByIdAsync(int id)
        => await _context.Clients.FindAsync(id);

    public async Task<Client> AddAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }
}