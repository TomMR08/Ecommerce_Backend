namespace Ecommerce.Application.DTOs.Dashboard;

public class DashboardResponseDto
{
    public SalesSummaryDto Summary { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
}