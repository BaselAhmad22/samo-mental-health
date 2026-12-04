using Microsoft.EntityFrameworkCore;
using Samo.Api.Models;

namespace Samo.Api.Data;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        if (!await db.Services.AnyAsync())
        {
            db.Services.AddRange(
                new ServiceOffering
                {
                    NameAr = "جلسة فردية",
                    NameEn = "Individual Therapy",
                    DescriptionAr = "مساحة آمنة للتحدث عن القلق، الضغط، أو التحديات اليومية مع أخصائي مرخّص.",
                    DescriptionEn = "A safe space to talk through anxiety, stress, or daily challenges with a licensed therapist.",
                    IconKey = "leaf",
                    DurationMinutes = 50,
                    Price = 120,
                    SortOrder = 1
                },
                new ServiceOffering
                {
                    NameAr = "استشارة أونلاين",
                    NameEn = "Online Consultation",
                    DescriptionAr = "جلسة فيديو مرنة من منزلك، بنفس الجودة والخصوصية.",
                    DescriptionEn = "A flexible video session from home, with the same care and privacy.",
                    IconKey = "video",
                    DurationMinutes = 45,
                    Price = 100,
                    SortOrder = 2
                },
                new ServiceOffering
                {
                    NameAr = "دعم الأزواج والعائلة",
                    NameEn = "Couples & Family Support",
                    DescriptionAr = "جلسات تساعد على تحسين التواصل وفهم احتياجات بعضكم البعض.",
                    DescriptionEn = "Sessions that help improve communication and mutual understanding.",
                    IconKey = "people",
                    DurationMinutes = 60,
                    Price = 160,
                    SortOrder = 3
                },
                new ServiceOffering
                {
                    NameAr = "برنامج إدارة التوتر",
                    NameEn = "Stress Management Program",
                    DescriptionAr = "خطة قصيرة الأمد لتقنيات التنفس، الوعي، وتنظيم المشاعر.",
                    DescriptionEn = "A short program for breathing, mindfulness, and emotional regulation skills.",
                    IconKey = "wave",
                    DurationMinutes = 40,
                    Price = 90,
                    SortOrder = 4
                }
            );
        }

        if (!await db.Therapists.AnyAsync())
        {
            db.Therapists.AddRange(
                new Therapist
                {
                    NameAr = "د. لينا الحسن",
                    NameEn = "Dr. Lina Al-Hassan",
                    TitleAr = "أخصائية نفسية سريرية",
                    TitleEn = "Clinical Psychologist",
                    SpecialtyAr = "القلق · الاكتئاب · الصدمات",
                    SpecialtyEn = "Anxiety · Depression · Trauma",
                    BioAr = "أكثر من عشر سنوات في مرافقة الأشخاص نحو استقرار عاطفي أوضح وخطوات عملية يومية.",
                    BioEn = "Over a decade supporting people toward clearer emotional stability and practical daily steps.",
                    AvatarColor = "#5B8A7A",
                    Initials = "LH",
                    YearsExperience = 12,
                    SortOrder = 1
                },
                new Therapist
                {
                    NameAr = "أ. كريم ناصيف",
                    NameEn = "Karim Nassif",
                    TitleAr = "معالج نفسي",
                    TitleEn = "Psychotherapist",
                    SpecialtyAr = "الضغط المهني · تقدير الذات",
                    SpecialtyEn = "Work stress · Self-esteem",
                    BioAr = "يركّز على بناء عادات لطيفة ومستدامة تساعد على استعادة التوازن دون أحكام.",
                    BioEn = "Focuses on gentle, sustainable habits that restore balance without judgment.",
                    AvatarColor = "#6B8CAE",
                    Initials = "KN",
                    YearsExperience = 8,
                    SortOrder = 2
                },
                new Therapist
                {
                    NameAr = "د. سارة منصور",
                    NameEn = "Dr. Sara Mansour",
                    TitleAr = "أخصائية صحة نفسية",
                    TitleEn = "Mental Health Specialist",
                    SpecialtyAr = "العلاقات · الدعم العائلي",
                    SpecialtyEn = "Relationships · Family support",
                    BioAr = "تساعد الأزواج والعائلات على إيجاد لغة مشتركة ومساحة أكثر دفئاً للتفاهم.",
                    BioEn = "Helps couples and families find a shared language and a warmer space for understanding.",
                    AvatarColor = "#C48B7A",
                    Initials = "SM",
                    YearsExperience = 10,
                    SortOrder = 3
                },
                new Therapist
                {
                    NameAr = "أ. يوسف درويش",
                    NameEn = "Youssef Darwish",
                    TitleAr = "مستشار نفسي",
                    TitleEn = "Psychological Counselor",
                    SpecialtyAr = "الشباب · التكيف والتغيير",
                    SpecialtyEn = "Youth · Life transitions",
                    BioAr = "يقدّم دعماً هادئاً في فترات التغيير، مع تركيز على الوضوح والثقة بالنفس.",
                    BioEn = "Offers calm guidance through life transitions, with focus on clarity and self-trust.",
                    AvatarColor = "#7A9E8E",
                    Initials = "YD",
                    YearsExperience = 6,
                    SortOrder = 4
                }
            );
        }

        await db.SaveChangesAsync();
    }
}
