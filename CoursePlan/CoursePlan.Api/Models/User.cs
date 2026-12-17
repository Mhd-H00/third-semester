using CoursePlan.Api.Enums;

namespace CoursePlan.Api.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Participant;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    
    public ICollection<Course> OwnedCourses { get; set; }
        = new List<Course>();

    
    public ICollection<Registration> Registrations { get; set; }
        = new List<Registration>();

    
    public ICollection<Registration> CreatedRegistrations { get; set; }
        = new List<Registration>();
}