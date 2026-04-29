namespace Ecommerce.Infrastructure.Services;

public class OrderCodeGeneratorService
{
    public string Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = Random.Shared.Next(1000, 9999);

        return $"ORD-{timestamp}-{random}";
    }
}