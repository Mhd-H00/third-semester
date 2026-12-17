using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Interfaces;

namespace CoursePlan.Tests.IntegrationTests;

public class TestCourseService : ICourseService
{
    public static readonly Guid TestCourseId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static CourseDetailsResponse CreateTestCourse()
    {
        var startsAtUtc = DateTime.UtcNow.AddDays(10);

        return new CourseDetailsResponse
        {
            Id = TestCourseId,
            CourseCode = "TEST-101",
            Title = "Integration Test Course",
            Description = "Course used for API integration testing.",
            Location = "Kristiansand",
            InstructorName = "Test Instructor",
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(4),
            RegistrationDeadlineUtc = startsAtUtc.AddDays(-1),
            Capacity = 10,
            ActiveRegistrations = 2,
            AvailableSpots = 8,
            Status = "Published",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            IsRegistrationOpen = true
        };
    }

    public Task<IReadOnlyList<CourseResponse>> GetCoursesAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CourseResponse> courses =
            new List<CourseResponse>
            {
                CreateTestCourse()
            };

        return Task.FromResult(courses);
    }

    public Task<CourseDetailsResponse> GetCourseByIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        if (courseId != TestCourseId)
        {
            throw new NotFoundException("Course not found.");
        }

        return Task.FromResult(CreateTestCourse());
    }

    public Task<CourseDetailsResponse> CreateCourseAsync(
        Guid instructorId,
        CreateCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException();
    }

    public Task<CourseDetailsResponse> UpdateCourseAsync(
        Guid courseId,
        Guid instructorId,
        UpdateCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException();
    }

    public Task DeleteCourseAsync(
        Guid courseId,
        Guid instructorId,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException();
    }
}