using System.ComponentModel.DataAnnotations;
using CoursePlan.Api.Enums;

namespace CoursePlan.Api.DTOs.Courses;

public class CreateCourseRequest
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9-]+$")]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Location { get; set; } = string.Empty;

    [Required]
    public DateTime? StartsAtUtc { get; set; }

    [Required]
    public DateTime? EndsAtUtc { get; set; }

    public DateTime? RegistrationDeadlineUtc { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    [EnumDataType(typeof(CourseStatus))]
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
}