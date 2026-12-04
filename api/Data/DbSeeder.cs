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
                    BioAr = "أكثر من عشر سنوات في مرافقة الأشخاص نحو استقرار عاطفي أوضح وخطوات عملية يومية. تؤمن بأن الشفاء يبدأ عندما نشعر بالأمان لنكون صادقين مع أنفسنا.",
                    BioEn = "Over a decade supporting people toward clearer emotional stability and practical daily steps. She believes healing begins when we feel safe enough to be honest with ourselves.",
                    EducationAr = "دكتوراه في علم النفس السريري · جامعة بيروت العربية",
                    EducationEn = "PhD in Clinical Psychology · Beirut Arab University",
                    LanguagesAr = "العربية · الإنجليزية",
                    LanguagesEn = "Arabic · English",
                    ApproachAr = "نهج تكاملي يجمع بين العلاج المعرفي السلوكي والعلاج المتمركز حول الشخص، مع احترام وتيرة كل شخص.",
                    ApproachEn = "An integrative approach combining CBT and person-centered therapy, respecting each person's pace.",
                    FocusAreasAr = "القلق المعمم، نوبات الهلع، الاكتئاب، اضطراب ما بعد الصدمة، احترام الذات",
                    FocusAreasEn = "Generalized anxiety, panic, depression, PTSD, self-worth",
                    SessionTypesAr = "حضوري · فيديو · صوت",
                    SessionTypesEn = "In-person · Video · Audio",
                    QuoteAr = "لست مضطراً أن تحمل كل شيء وحدك.",
                    QuoteEn = "You do not have to carry everything alone.",
                    AvailabilityAr = "الأحد إلى الخميس · مواعيد مسائية متاحة",
                    AvailabilityEn = "Sunday to Thursday · Evening slots available",
                    AvatarColor = "#397A4A",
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
                    BioAr = "يركّز على بناء عادات لطيفة ومستدامة تساعد على استعادة التوازن دون أحكام. يعمل كثيراً مع المهنيين والشباب في مراحل التحول.",
                    BioEn = "Focuses on gentle, sustainable habits that restore balance without judgment. Often works with professionals and young adults in life transitions.",
                    EducationAr = "ماجستير في الإرشاد النفسي · الجامعة اللبنانية",
                    EducationEn = "MA in Psychological Counseling · Lebanese University",
                    LanguagesAr = "العربية · الإنجليزية · الفرنسية",
                    LanguagesEn = "Arabic · English · French",
                    ApproachAr = "علاج معرفي سلوكي مختصر مع أدوات عملية للتنظيم العاطفي وإدارة الوقت والطاقة.",
                    ApproachEn = "Brief CBT with practical tools for emotional regulation, time, and energy management.",
                    FocusAreasAr = "الاحتراق الوظيفي، القلق الاجتماعي، الثقة بالنفس، اتخاذ القرار",
                    FocusAreasEn = "Burnout, social anxiety, confidence, decision-making",
                    SessionTypesAr = "فيديو · دردشة مؤجلة",
                    SessionTypesEn = "Video · Async messaging",
                    QuoteAr = "التقدم الصغير الذي يتكرر أهم من القفزة الكبيرة التي لا تدوم.",
                    QuoteEn = "Small progress that repeats matters more than a leap that does not last.",
                    AvailabilityAr = "الاثنين إلى السبت · صباحي ومسائي",
                    AvailabilityEn = "Monday to Saturday · Morning and evening",
                    AvatarColor = "#457777",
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
                    BioAr = "تساعد الأزواج والعائلات على إيجاد لغة مشتركة ومساحة أكثر دفئاً للتفاهم. تؤمن بأن العلاقات تتحسن عندما يتعلّم الناس الاستماع بأمان.",
                    BioEn = "Helps couples and families find a shared language and a warmer space for understanding. Believes relationships improve when people learn to listen safely.",
                    EducationAr = "دكتوراه في العلاج الأسري · الجامعة الأميركية في بيروت",
                    EducationEn = "PhD in Family Therapy · American University of Beirut",
                    LanguagesAr = "العربية · الإنجليزية",
                    LanguagesEn = "Arabic · English",
                    ApproachAr = "علاج منظومي للأزواج والعائلات مع تمارين تواصل واضحة بين الجلسات.",
                    ApproachEn = "Systemic couples and family therapy with clear communication exercises between sessions.",
                    FocusAreasAr = "الصراع الزوجي، الأبوة والأمومة، الحدود الصحية، الحزن داخل العائلة",
                    FocusAreasEn = "Marital conflict, parenting, healthy boundaries, family grief",
                    SessionTypesAr = "حضوري · فيديو للزوجين",
                    SessionTypesEn = "In-person · Couples video",
                    QuoteAr = "الفهم لا يعني الاتفاق دائماً، لكنه يفتح الباب للسلام.",
                    QuoteEn = "Understanding does not always mean agreeing, but it opens the door to peace.",
                    AvailabilityAr = "الثلاثاء إلى السبت · جلسات زوجية مساءً",
                    AvailabilityEn = "Tuesday to Saturday · Couples evenings",
                    AvatarColor = "#C47B5A",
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
                    BioAr = "يقدّم دعماً هادئاً في فترات التغيير، مع تركيز على الوضوح والثقة بالنفس. مناسب لمن يمر بمرحلة دراسية أو مهنية جديدة.",
                    BioEn = "Offers calm guidance through life transitions, with focus on clarity and self-trust. A good fit for academic or career turning points.",
                    EducationAr = "ماجستير في علم النفس التطبيقي · جامعة دمشق",
                    EducationEn = "MA in Applied Psychology · Damascus University",
                    LanguagesAr = "العربية · الإنجليزية",
                    LanguagesEn = "Arabic · English",
                    ApproachAr = "إرشاد مبني على الحلول مع تمارين وعي قصيرة وقابلة للتطبيق يومياً.",
                    ApproachEn = "Solution-focused counseling with short mindfulness practices for daily life.",
                    FocusAreasAr = "الهوية، القلق المستقبلي، العلاقات الاجتماعية، التحفيز",
                    FocusAreasEn = "Identity, future anxiety, social relationships, motivation",
                    SessionTypesAr = "فيديو · حضوري",
                    SessionTypesEn = "Video · In-person",
                    QuoteAr = "يمكنك أن تتغيّر برفق، دون أن تفقد نفسك.",
                    QuoteEn = "You can change gently without losing yourself.",
                    AvailabilityAr = "يومياً ما عدا الجمعة · مواعيد مرنة للطلاب",
                    AvailabilityEn = "Daily except Friday · Flexible student hours",
                    AvatarColor = "#5FAA41",
                    Initials = "YD",
                    YearsExperience = 6,
                    SortOrder = 4
                }
            );
        }

        await db.SaveChangesAsync();
    }
}
