using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samo.Api.Data;

namespace Samo.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var canConnect = await db.Database.CanConnectAsync();
        return Ok(new
        {
            status = canConnect ? "ok" : "degraded",
            service = "Samo Mental Health API",
            database = canConnect ? "connected" : "unreachable",
            utc = DateTime.UtcNow
        });
    }
}
