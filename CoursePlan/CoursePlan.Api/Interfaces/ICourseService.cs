using CoursePlan.Api.DTOs.Courses;

namespace CoursePlan.Api.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponse>> GetCoursesAsync(
        CancellationToken cancellationToken = default);

    Task<CourseDetailsResponse> GetCourseByIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task<CourseDetailsResponse> CreateCourseAsync(
        Guid instructorId,
        CreateCourseRequest request,
        CancellationToken cancellationToken = default);

    Task<CourseDetailsResponse> UpdateCourseAsync(
        Guid courseId,
        Guid instructorId,
        UpdateCourseRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteCourseAsync(
        Guid courseId,
        Guid instructorId,
        CancellationToken cancellationToken = default);
}