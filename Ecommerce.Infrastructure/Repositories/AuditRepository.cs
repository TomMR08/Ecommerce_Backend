using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using Ecommerce.Infrastructure.Persistence.Context;

namespace Ecommerce.Infrastructure.Repositories;

public class AuditRepository : IAuditRepository
{
	private readonly EcommerceDbContext _context;

	public AuditRepository(EcommerceDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(Audit audit)
	{
		await _context.Audits.AddAsync(audit);
		await _context.SaveChangesAsync();
	}
}