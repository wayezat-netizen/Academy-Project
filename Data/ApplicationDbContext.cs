using Microsoft.EntityFrameworkCore;
using ZamZamAcademy.Models;

namespace ZamZamAcademy.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<TrialRequest> TrialRequests => Set<TrialRequest>();
    public DbSet<Tutor> Tutors => Set<Tutor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.StudentName).IsRequired().HasMaxLength(100);
            e.Property(x => x.ParentName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(255);
            e.Property(x => x.Country).IsRequired().HasMaxLength(100);
            e.Property(x => x.CountryCode).IsRequired().HasMaxLength(5);
            e.Property(x => x.WhatsAppNumber).IsRequired().HasMaxLength(25);
            e.Property(x => x.CityOrRegion).IsRequired().HasMaxLength(100);
            e.Property(x => x.PreferredClassTime).IsRequired().HasMaxLength(100);
            e.Property(x => x.StudentAge).HasMaxLength(50);
            e.Property(x => x.CourseType).HasMaxLength(50);
            e.Property(x => x.SelectedCourse).HasMaxLength(150);
            e.Property(x => x.TutorPreference).HasMaxLength(20).HasDefaultValue("No Preference");
            e.Property(x => x.AssignedTutorId);
            e.Property(x => x.Subject).HasMaxLength(150);
            e.Property(x => x.Status).IsRequired().HasMaxLength(50);
            e.Property(x => x.AdminNotes).HasMaxLength(1000);
            e.Property(x => x.CameFromTrial).HasDefaultValue(false);
        });

        modelBuilder.Entity<TrialRequest>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.StudentName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(255);
            e.Property(x => x.ParentName).HasMaxLength(100);
            e.Property(x => x.Country).HasMaxLength(100);
            e.Property(x => x.CountryCode).HasMaxLength(5);
            e.Property(x => x.WhatsAppNumber).HasMaxLength(25);
            e.Property(x => x.StudentAge).HasMaxLength(50);
            e.Property(x => x.CourseType).HasMaxLength(50);
            e.Property(x => x.CourseOfInterest).HasMaxLength(150);
            e.Property(x => x.TutorPreference).HasMaxLength(20).HasDefaultValue("No Preference");
            e.Property(x => x.AssignedTutorId);
            e.Property(x => x.PreferredTime).HasMaxLength(100);
            e.Property(x => x.MeetLink).HasMaxLength(500);
            e.Property(x => x.Status).IsRequired().HasMaxLength(50);
            e.Property(x => x.AdminNotes).HasMaxLength(1000);
            e.Property(x => x.StatusUpdatedAt);
        });

        modelBuilder.Entity<Tutor>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(255);
            e.Property(x => x.WhatsAppNumber).HasMaxLength(25);
            e.Property(x => x.Specialty).HasMaxLength(50).HasDefaultValue("Quran");
            e.Property(x => x.Gender).HasMaxLength(20).HasDefaultValue("No Preference");
            e.Property(x => x.Status).HasMaxLength(50).HasDefaultValue("Available");
            e.Property(x => x.Timezone).HasMaxLength(100);
            e.Property(x => x.Notes).HasMaxLength(1000);
        });
    }
}
