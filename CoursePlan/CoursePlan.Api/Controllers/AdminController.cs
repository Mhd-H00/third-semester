using CoursePlan.Api.DTOs.Admin;
using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursePlan.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Administrator))]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IExcelExportService _excelExportService;

    public AdminController(
        IAdminService adminService,
        IExcelExportService excelExportService)
    {
        _adminService = adminService;
        _excelExportService = excelExportService;
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(IReadOnlyList<AdminUserResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    public async Task<ActionResult<IReadOnlyList<AdminUserResponse>>>
        GetUsers(CancellationToken cancellationToken)
    {
        var users = await _adminService.GetUsersAsync(
            cancellationToken);

        return Ok(users);
    }

    [HttpGet("courses")]
    [ProducesResponseType(typeof(IReadOnlyList<CourseDetailsResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    public async Task<ActionResult<IReadOnlyList<CourseDetailsResponse>>>
        GetCourses(CancellationToken cancellationToken)
    {
        var courses = await _adminService.GetCoursesAsync(
            cancellationToken);

        return Ok(courses);
    }

    [HttpGet("courses/{courseId:guid}/registrations")]
    [ProducesResponseType(typeof(IReadOnlyList<AdminRegistrationResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<IReadOnlyList<AdminRegistrationResponse>>>
        GetCourseRegistrations(
            Guid courseId,
            CancellationToken cancellationToken)
    {
        var registrations =
            await _adminService.GetCourseRegistrationsAsync(
                courseId,
                cancellationToken);

        return Ok(registrations);
    }

    [HttpPost("courses/{courseId:guid}/registrations")]
    [ProducesResponseType(typeof(AdminRegistrationResponse), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<ActionResult<AdminRegistrationResponse>>
        RegisterParticipant(
            Guid courseId,
            [FromBody] ManualRegistrationRequest request,
            CancellationToken cancellationToken)
    {
        var administratorId = GetCurrentUserId();

        var registration =
            await _adminService.RegisterParticipantAsync(
                courseId,
                administratorId,
                request,
                cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            registration);
    }

    [HttpDelete("registrations/{registrationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> CancelRegistration(
        Guid registrationId,
        CancellationToken cancellationToken)
    {
        var administratorId = GetCurrentUserId();

        await _adminService.CancelRegistrationAsync(
            registrationId,
            administratorId,
            cancellationToken);

        return NoContent();
    }

    [HttpGet("courses/{courseId:guid}/export")]
    [ProducesResponseType(typeof(FileContentResult), 200,
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ExportCourseRegistrations(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var result =
            await _excelExportService.ExportCourseRegistrationsAsync(
                courseId,
                cancellationToken);

        return File(
            result.Content,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            result.FileName);
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(User.FindFirst("sub")!.Value);
    }
}