using CoursePlan.Api.DTOs.Registrations;

namespace CoursePlan.Api.Interfaces;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterAsync(
        Guid courseId,
        Guid participantId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RegistrationResponse>> GetMyRegistrationsAsync(
        Guid participantId,
        CancellationToken cancellationToken = default);

    Task CancelRegistrationAsync(
        Guid registrationId,
        Guid participantId,
        CancellationToken cancellationToken = default);
}