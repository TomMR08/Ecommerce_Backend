using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces;

public interface IAuditRepository
{
    Task AddAsync(Audit audit);
}