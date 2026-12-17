using System.ComponentModel.DataAnnotations;

namespace CoursePlan.Api.DTOs.Admin;

public class ManualRegistrationRequest
{
    [Required]
    public Guid? ParticipantUserId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string OverrideReason { get; set; } = string.Empty;
}