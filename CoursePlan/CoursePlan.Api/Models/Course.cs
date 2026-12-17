using CoursePlan.Api.Enums;

namespace CoursePlan.Api.Models;


public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OwnerUserId { get; set; }

    
    public string CourseCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime StartsAtUtc { get; set; }

    public DateTime EndsAtUtc { get; set; }

    
    public DateTime RegistrationDeadlineUtc { get; set; }

    public string Location { get; set; } = string.Empty;

    public uint Capacity { get; set; }

    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    
    public User Owner { get; set; } = null!;

    
    public ICollection<Registration> Registrations { get; set; }
        = new List<Registration>();
}