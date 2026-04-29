using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

public class HealthController : BaseApiController
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            success = true,
            message = "Ecommerce API is running successfully."
        });
    }
}