using Microsoft.AspNetCore.Mvc;

namespace ApiNet.Controllers;

[Route("/")]
public class HomeController : BaseController
{
    [HttpGet]
    public IActionResult GetApiInfo()
    {
        return Ok(new
        {
            name = "ApiNet",
            version = "v1",
            status = "running",
            documentation = "/swagger"
        });
    }

    [HttpGet("/health")]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            checkedAt = DateTime.UtcNow
        });
    }
}
