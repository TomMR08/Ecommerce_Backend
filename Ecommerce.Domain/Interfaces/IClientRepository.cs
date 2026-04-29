using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(int id);
    Task<Client> AddAsync(Client client);
}