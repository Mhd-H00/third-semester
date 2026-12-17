using CoursePlan.Api.DTOs.Registrations;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursePlan.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Participant))]
[Route("api/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(
        IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("/api/courses/{courseId:guid}/registrations")]
    [ProducesResponseType(typeof(RegistrationResponse), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<ActionResult<RegistrationResponse>> Register(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var participantId = GetCurrentUserId();

        var registration = await _registrationService.RegisterAsync(
            courseId,
            participantId,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            registration);
    }

    [HttpGet("mine")]
    [ProducesResponseType(
        typeof(IReadOnlyList<RegistrationResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    public async Task<ActionResult<IReadOnlyList<RegistrationResponse>>>
        GetMyRegistrations(CancellationToken cancellationToken)
    {
        var participantId = GetCurrentUserId();

        var registrations =
            await _registrationService.GetMyRegistrationsAsync(
                participantId,
                cancellationToken);

        return Ok(registrations);
    }

    [HttpDelete("{registrationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> CancelRegistration(
        Guid registrationId,
        CancellationToken cancellationToken)
    {
        var participantId = GetCurrentUserId();

        await _registrationService.CancelRegistrationAsync(
            registrationId,
            participantId,
            cancellationToken);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(User.FindFirst("sub")!.Value);
    }
}