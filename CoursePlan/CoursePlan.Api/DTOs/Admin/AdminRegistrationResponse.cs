using CoursePlan.Api.DTOs.Registrations;

namespace CoursePlan.Api.DTOs.Admin;

public class AdminRegistrationResponse : RegistrationResponse
{
    public Guid ParticipantUserId { get; set; }

    public string ParticipantName { get; set; } = string.Empty;

    public string ParticipantEmail { get; set; } = string.Empty;

    public Guid RegisteredByUserId { get; set; }

    public string RegisteredByName { get; set; } = string.Empty;

    public string? OverrideReason { get; set; }
}