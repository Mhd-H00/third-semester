namespace CoursePlan.Api.DTOs.Courses;

public class CourseResponse
{
    public Guid Id { get; set; }

    public string CourseCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime StartsAtUtc { get; set; }

    public DateTime EndsAtUtc { get; set; }

    public DateTime RegistrationDeadlineUtc { get; set; }

    public uint Capacity { get; set; }

    public int ActiveRegistrations { get; set; }

    public long AvailableSpots { get; set; }

    public string Status { get; set; } = string.Empty;
}