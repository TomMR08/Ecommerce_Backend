using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Infrastructure.Services;

public class AuditService
{
    private readonly IAuditRepository _auditRepository;

    public AuditService(IAuditRepository auditRepository)
    {
        _auditRepository = auditRepository;
    }

    public async Task RegisterAsync(
        string tableName,
        string action,
        int recordId,
        string? oldValues,
        string? newValues,
        string user)
    {
        var audit = new Audit
        {
            TableName = tableName,
            Action = action,
            RecordId = recordId,
            OldValues = oldValues,
            NewValues = newValues,
            User = user,
            EventDate = DateTime.UtcNow
        };

        await _auditRepository.AddAsync(audit);
    }
}