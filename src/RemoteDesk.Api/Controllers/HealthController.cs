using Microsoft.AspNetCore.Mvc;

namespace RemoteDesk.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Online",
            Application = "RemoteDesk.Api",
            Machine = Environment.MachineName,
            Timestamp = DateTimeOffset.UtcNow
        });
    }
}