using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samo.Api.Data;

namespace Samo.Api.Controllers;

[ApiController]
[Route("api/therapists")]
public class TherapistsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await db.Therapists
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .Select(t => new
            {
                t.Id,
                name_ar = t.NameAr,
                name_en = t.NameEn,
                title_ar = t.TitleAr,
                title_en = t.TitleEn,
                bio_ar = t.BioAr,
                bio_en = t.BioEn,
                specialty_ar = t.SpecialtyAr,
                specialty_en = t.SpecialtyEn,
                avatar_color = t.AvatarColor,
                initials = t.Initials,
                years_experience = t.YearsExperience
            })
            .ToListAsync();

        return Ok(items);
    }
}
