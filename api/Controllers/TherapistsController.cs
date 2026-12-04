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
            .Select(t => MapSummary(t))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await db.Therapists
            .AsNoTracking()
            .Where(t => t.IsActive && t.Id == id)
            .Select(t => MapDetail(t))
            .FirstOrDefaultAsync();

        return item is null ? NotFound(new { message = "Therapist not found." }) : Ok(item);
    }

    private static object MapSummary(Models.Therapist t) => new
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
    };

    private static object MapDetail(Models.Therapist t) => new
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
        education_ar = t.EducationAr,
        education_en = t.EducationEn,
        languages_ar = t.LanguagesAr,
        languages_en = t.LanguagesEn,
        approach_ar = t.ApproachAr,
        approach_en = t.ApproachEn,
        focus_areas_ar = t.FocusAreasAr,
        focus_areas_en = t.FocusAreasEn,
        session_types_ar = t.SessionTypesAr,
        session_types_en = t.SessionTypesEn,
        quote_ar = t.QuoteAr,
        quote_en = t.QuoteEn,
        availability_ar = t.AvailabilityAr,
        availability_en = t.AvailabilityEn,
        avatar_color = t.AvatarColor,
        initials = t.Initials,
        years_experience = t.YearsExperience
    };
}
