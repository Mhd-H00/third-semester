namespace CoursePlan.Api.DTOs.Registrations;

public class RegistrationResponse
{
    public Guid Id { get; set; }

    public Guid CourseId { get; set; }

    public string CourseCode { get; set; } = string.Empty;

    public string CourseTitle { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime StartsAtUtc { get; set; }

    public DateTime EndsAtUtc { get; set; }

    public DateTime RegisteredAtUtc { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    public string RegistrationMethod { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}