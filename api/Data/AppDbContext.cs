using Microsoft.EntityFrameworkCore;
using Samo.Api.Models;

namespace Samo.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Therapist> Therapists => Set<Therapist>();
    public DbSet<ServiceOffering> Services => Set<ServiceOffering>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Therapist>(e =>
        {
            e.ToTable("therapists");
            e.HasKey(x => x.Id);
            e.Property(x => x.NameAr).HasMaxLength(120).IsRequired();
            e.Property(x => x.NameEn).HasMaxLength(120).IsRequired();
            e.Property(x => x.TitleAr).HasMaxLength(160);
            e.Property(x => x.TitleEn).HasMaxLength(160);
            e.Property(x => x.SpecialtyAr).HasMaxLength(200);
            e.Property(x => x.SpecialtyEn).HasMaxLength(200);
            e.Property(x => x.EducationAr).HasMaxLength(240);
            e.Property(x => x.EducationEn).HasMaxLength(240);
            e.Property(x => x.LanguagesAr).HasMaxLength(120);
            e.Property(x => x.LanguagesEn).HasMaxLength(120);
            e.Property(x => x.SessionTypesAr).HasMaxLength(160);
            e.Property(x => x.SessionTypesEn).HasMaxLength(160);
            e.Property(x => x.QuoteAr).HasMaxLength(240);
            e.Property(x => x.QuoteEn).HasMaxLength(240);
            e.Property(x => x.AvailabilityAr).HasMaxLength(200);
            e.Property(x => x.AvailabilityEn).HasMaxLength(200);
            e.Property(x => x.AvatarColor).HasMaxLength(20);
            e.Property(x => x.Initials).HasMaxLength(4);
        });

        modelBuilder.Entity<ServiceOffering>(e =>
        {
            e.ToTable("services");
            e.HasKey(x => x.Id);
            e.Property(x => x.NameAr).HasMaxLength(140).IsRequired();
            e.Property(x => x.NameEn).HasMaxLength(140).IsRequired();
            e.Property(x => x.IconKey).HasMaxLength(40);
            e.Property(x => x.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Appointment>(e =>
        {
            e.ToTable("appointments");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(40).IsRequired();
            e.Property(x => x.Email).HasMaxLength(160);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.BookingReference).HasMaxLength(20).IsRequired();
            e.Property(x => x.PreferredLanguage).HasMaxLength(8);
            e.HasIndex(x => x.BookingReference).IsUnique();
            e.HasOne(x => x.Service).WithMany(s => s.Appointments).HasForeignKey(x => x.ServiceId);
            e.HasOne(x => x.Therapist).WithMany(t => t.Appointments).HasForeignKey(x => x.TherapistId);
        });
    }
}
