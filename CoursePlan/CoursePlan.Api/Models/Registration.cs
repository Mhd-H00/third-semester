using CoursePlan.Api.Enums;

namespace CoursePlan.Api.Models;


public class Registration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CourseId { get; set; }

    public Guid ParticipantUserId { get; set; }

    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAtUtc { get; set; }

    
    public Guid? ActiveParticipantUserId { get; private set; }

    
    public Guid RegisteredByUserId { get; set; }

    
    public RegistrationMethod RegistrationMethod { get; set; }
        = RegistrationMethod.Online;

    
    public string? OverrideReason { get; set; }

    
    public Course Course { get; set; } = null!;

    public User Participant { get; set; } = null!;

    public User RegisteredByUser { get; set; } = null!;
}