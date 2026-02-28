using Microsoft.AspNetCore.Mvc;

namespace NexusHub.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet("/health")]
    public IActionResult Check() => Ok(new { status = "healthy" });
}
