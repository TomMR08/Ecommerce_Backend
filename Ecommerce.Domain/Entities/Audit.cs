namespace Ecommerce.Domain.Entities;

public class Audit
{
    public int Id { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string User { get; set; } = string.Empty;
    public DateTime EventDate { get; set; } = DateTime.UtcNow;
}