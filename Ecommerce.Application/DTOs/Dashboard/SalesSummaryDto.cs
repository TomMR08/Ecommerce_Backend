namespace Ecommerce.Application.DTOs.Dashboard;

public class SalesSummaryDto
{
    public decimal TotalSales { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
}