namespace CoursePlan.Api.DTOs.Courses;

public class CourseDetailsResponse : CourseResponse
{
    public string Description { get; set; } = string.Empty;

    public string InstructorName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public bool IsRegistrationOpen { get; set; }
}