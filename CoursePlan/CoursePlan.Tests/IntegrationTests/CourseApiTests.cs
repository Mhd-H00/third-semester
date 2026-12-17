using System.Net;
using System.Net.Http.Json;
using CoursePlan.Api.DTOs.Courses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CoursePlan.Tests.IntegrationTests;

public class CourseApiTests
    : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly HttpClient _client;

    public CourseApiTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task GetCourses_AnonymousUser_ReturnsPublishedCourses()
    {
        var response = await _client.GetAsync(
            "/api/courses");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var courses = await response.Content
            .ReadFromJsonAsync<List<CourseResponse>>();

        Assert.NotNull(courses);

        var course = Assert.Single(courses);

        Assert.Equal(
            TestCourseService.TestCourseId,
            course.Id);

        Assert.Equal("TEST-101", course.CourseCode);
        Assert.Equal("Published", course.Status);
        Assert.Equal(2, course.ActiveRegistrations);
        Assert.Equal(8L, course.AvailableSpots);
    }

    [Fact]
    public async Task GetCourseById_ExistingCourse_ReturnsCourseDetails()
    {
        var response = await _client.GetAsync(
            $"/api/courses/{TestCourseService.TestCourseId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var course = await response.Content
            .ReadFromJsonAsync<CourseDetailsResponse>();

        Assert.NotNull(course);

        Assert.Equal(
            TestCourseService.TestCourseId,
            course.Id);

        Assert.Equal(
            "Integration Test Course",
            course.Title);

        Assert.Equal(
            "Test Instructor",
            course.InstructorName);

        Assert.True(course.IsRegistrationOpen);
    }

    [Fact]
    public async Task GetCourseById_UnknownCourse_ReturnsNotFound()
    {
        var courseId = Guid.Empty;

        var response = await _client.GetAsync(
            $"/api/courses/{courseId}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal(404, problem.Status);

        Assert.Equal(
            "Course not found.",
            problem.Detail);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CreateCourse_AnonymousUser_ReturnsUnauthorized()
    {
        var startsAtUtc = DateTime.UtcNow.AddDays(10);

        var request = new
        {
            courseCode = "TEST-202",
            title = "Unauthorized Test Course",
            description = "Course used for authorization testing.",
            location = "Kristiansand",
            startsAtUtc,
            endsAtUtc = startsAtUtc.AddHours(4),
            capacity = 10
        };

        var response = await _client.PostAsJsonAsync(
            "/api/courses",
            request);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetAdminUsers_AnonymousUser_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync(
            "/api/admin/users");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task RegisterUser_InvalidRequest_ReturnsBadRequest()
    {
        var request = new
        {
            email = "invalid-email",
            password = "short",
            displayName = ""
        };

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.NotEmpty(problem.Errors);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}