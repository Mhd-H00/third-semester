using CoursePlan.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursePlan.Api.Data;

public class CoursePlanDbContext : DbContext
{
    public CoursePlanDbContext(
        DbContextOptions<CoursePlanDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUsers(modelBuilder);
        ConfigureCourses(modelBuilder);
        ConfigureRegistrations(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();

        entity.ToTable("users");

        entity.HasKey(u => u.Id);

        entity.Property(u => u.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)");

        entity.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(254)
            .IsRequired();

        entity.HasIndex(u => u.Email)
            .IsUnique();

        entity.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(u => u.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(120)
            .IsRequired();

        entity.Property(u => u.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasColumnType(
                "enum('Participant','Instructor','Administrator')")
            .IsRequired();

        entity.Property(u => u.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();
    }

    private static void ConfigureCourses(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Course>();

        entity.ToTable("courses");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)");

        entity.Property(c => c.OwnerUserId)
            .HasColumnName("owner_user_id")
            .HasColumnType("char(36)")
            .IsRequired();

        entity.Property(c => c.CourseCode)
            .HasColumnName("course_code")
            .HasMaxLength(20)
            .IsRequired();

        entity.HasIndex(c => c.CourseCode)
            .IsUnique();

        entity.Property(c => c.Title)
            .HasColumnName("title")
            .HasMaxLength(180)
            .IsRequired();

        entity.Property(c => c.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        entity.Property(c => c.StartsAtUtc)
            .HasColumnName("starts_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.Property(c => c.EndsAtUtc)
            .HasColumnName("ends_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.Property(c => c.RegistrationDeadlineUtc)
            .HasColumnName("registration_deadline_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.Property(c => c.Location)
            .HasColumnName("location")
            .HasMaxLength(180)
            .IsRequired();

        entity.Property(c => c.Capacity)
            .HasColumnName("capacity")
            .HasColumnType("int unsigned")
            .IsRequired();

        entity.Property(c => c.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasColumnType("enum('Draft','Published','Cancelled')")
            .IsRequired();

        entity.Property(c => c.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.Property(c => c.UpdatedAtUtc)
            .HasColumnName("updated_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.HasOne(c => c.Owner)
            .WithMany(u => u.OwnedCourses)
            .HasForeignKey(c => c.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureRegistrations(
        ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Registration>();

        entity.ToTable("registrations");

        entity.HasKey(r => r.Id);

        entity.Property(r => r.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)");

        entity.Property(r => r.CourseId)
            .HasColumnName("course_id")
            .HasColumnType("char(36)")
            .IsRequired();

        entity.Property(r => r.ParticipantUserId)
            .HasColumnName("participant_user_id")
            .HasColumnType("char(36)")
            .IsRequired();

        entity.Property(r => r.RegisteredAtUtc)
            .HasColumnName("registered_at_utc")
            .HasColumnType("datetime(6)")
            .IsRequired();

        entity.Property(r => r.CancelledAtUtc)
            .HasColumnName("cancelled_at_utc")
            .HasColumnType("datetime(6)");

        entity.Property(r => r.ActiveParticipantUserId)
            .HasColumnName("active_participant_user_id")
            .HasColumnType("char(36)")
            .HasComputedColumnSql(
                "CASE WHEN cancelled_at_utc IS NULL " +
                "THEN participant_user_id ELSE NULL END",
                stored: true);

        entity.HasIndex(r => new
        {
            r.CourseId,
            r.ActiveParticipantUserId
        })
        .IsUnique();

        entity.Property(r => r.RegisteredByUserId)
            .HasColumnName("registered_by_user_id")
            .HasColumnType("char(36)")
            .IsRequired();

        entity.Property(r => r.RegistrationMethod)
            .HasColumnName("registration_method")
            .HasConversion<string>()
            .HasColumnType("enum('Online','Manual')")
            .IsRequired();

        entity.Property(r => r.OverrideReason)
            .HasColumnName("override_reason")
            .HasMaxLength(500);

        entity.HasOne(r => r.Course)
            .WithMany(c => c.Registrations)
            .HasForeignKey(r => r.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(r => r.Participant)
            .WithMany(u => u.Registrations)
            .HasForeignKey(r => r.ParticipantUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(r => r.RegisteredByUser)
            .WithMany(u => u.CreatedRegistrations)
            .HasForeignKey(r => r.RegisteredByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}