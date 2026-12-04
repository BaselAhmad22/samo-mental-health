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
    public string AvatarColor { get; set; } = "#5B8A7A";
    public string Initials { get; set; } = "";
    public int YearsExperience { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
