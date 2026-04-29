namespace Ecommerce.Domain.Entities;

public class Cart
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Client Client { get; set; } = null!;
    public ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
}