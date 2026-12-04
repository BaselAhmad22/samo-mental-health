using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samo.Api.Data;

namespace Samo.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await db.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .Select(s => new
            {
                s.Id,
                name_ar = s.NameAr,
                name_en = s.NameEn,
                description_ar = s.DescriptionAr,
                description_en = s.DescriptionEn,
                icon_key = s.IconKey,
                duration_minutes = s.DurationMinutes,
                price = s.Price
            })
            .ToListAsync();

        return Ok(items);
    }
}
