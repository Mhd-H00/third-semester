using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursePlan.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CourseResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetCourses(
        CancellationToken cancellationToken)
    {
        var courses = await _courseService.GetCoursesAsync(
            cancellationToken);

        return Ok(courses);
    }

    [HttpGet("{courseId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CourseDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDetailsResponse>> GetCourseById(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var course = await _courseService.GetCourseByIdAsync(
            courseId,
            cancellationToken);

        return Ok(course);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(typeof(CourseDetailsResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDetailsResponse>> CreateCourse(
        [FromBody] CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var instructorId = GetCurrentUserId();

        var course = await _courseService.CreateCourseAsync(
            instructorId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetCourseById),
            new { courseId = course.Id },
            course);
    }

    [HttpPut("{courseId:guid}")]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(typeof(CourseDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDetailsResponse>> UpdateCourse(
        Guid courseId,
        [FromBody] UpdateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var instructorId = GetCurrentUserId();

        var course = await _courseService.UpdateCourseAsync(
            courseId,
            instructorId,
            request,
            cancellationToken);

        return Ok(course);
    }

    [HttpDelete("{courseId:guid}")]
    [Authorize(Roles = nameof(UserRole.Instructor))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteCourse(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var instructorId = GetCurrentUserId();

        await _courseService.DeleteCourseAsync(
            courseId,
            instructorId,
            cancellationToken);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(User.FindFirst("sub")!.Value);
    }
}