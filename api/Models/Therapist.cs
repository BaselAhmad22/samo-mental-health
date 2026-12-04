namespace Samo.Api.Models;

public class Therapist
{
    public int Id { get; set; }
    public string NameAr { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string TitleAr { get; set; } = "";
    public string TitleEn { get; set; } = "";
    public string BioAr { get; set; } = "";
    public string BioEn { get; set; } = "";
    public string SpecialtyAr { get; set; } = "";
    public string SpecialtyEn { get; set; } = "";
    public string EducationAr { get; set; } = "";
    public string EducationEn { get; set; } = "";
    public string LanguagesAr { get; set; } = "";
    public string LanguagesEn { get; set; } = "";
    public string ApproachAr { get; set; } = "";
    public string ApproachEn { get; set; } = "";
    public string FocusAreasAr { get; set; } = "";
    public string FocusAreasEn { get; set; } = "";
    public string SessionTypesAr { get; set; } = "";
    public string SessionTypesEn { get; set; } = "";
    public string QuoteAr { get; set; } = "";
    public string QuoteEn { get; set; } = "";
    public string AvailabilityAr { get; set; } = "";
    public string AvailabilityEn { get; set; } = "";
    public string AvatarColor { get; set; } = "#397A4A";
    public string Initials { get; set; } = "";
    public int YearsExperience { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
