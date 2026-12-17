using CoursePlan.Api.DTOs.Admin;
using CoursePlan.Api.DTOs.Courses;

namespace CoursePlan.Api.Interfaces;

public interface IAdminService
{
    Task<IReadOnlyList<AdminUserResponse>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CourseDetailsResponse>> GetCoursesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdminRegistrationResponse>> GetCourseRegistrationsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);

    Task<AdminRegistrationResponse> RegisterParticipantAsync(
        Guid courseId,
        Guid administratorId,
        ManualRegistrationRequest request,
        CancellationToken cancellationToken = default);

    Task CancelRegistrationAsync(
        Guid registrationId,
        Guid administratorId,
        CancellationToken cancellationToken = default);
}