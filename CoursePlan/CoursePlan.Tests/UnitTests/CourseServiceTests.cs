using CoursePlan.Api.Data;
using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CoursePlan.Tests.UnitTests;

public class CourseServiceTests
{
    private static CoursePlanDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<CoursePlanDbContext>()
                .Options;

        return new CoursePlanDbContext(options);
    }

    private static CreateCourseRequest CreateValidRequest()
    {
        var startsAtUtc = DateTime.UtcNow.AddDays(10);

        return new CreateCourseRequest
        {
            CourseCode = "TEST-101",
            Title = "Test Course",
            Description = "Course used for unit testing.",
            Location = "Kristiansand",
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(4),
            RegistrationDeadlineUtc = startsAtUtc.AddDays(-1),
            Capacity = 10,
            Status = CourseStatus.Published
        };
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateCourseAsync_InvalidCapacity_ThrowsBadRequest(
        int capacity)
    {
        await using var context = CreateContext();

        var service = new CourseService(
            context,
            NullLogger<CourseService>.Instance);

        var request = CreateValidRequest();
        request.Capacity = capacity;

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateCourseAsync(
                Guid.NewGuid(),
                request));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateCourseAsync_EmptyTitle_ThrowsBadRequest(
        string title)
    {
        await using var context = CreateContext();

        var service = new CourseService(
            context,
            NullLogger<CourseService>.Instance);

        var request = CreateValidRequest();
        request.Title = title;

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateCourseAsync(
                Guid.NewGuid(),
                request));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateCourseAsync_EmptyLocation_ThrowsBadRequest(
        string location)
    {
        await using var context = CreateContext();

        var service = new CourseService(
            context,
            NullLogger<CourseService>.Instance);

        var request = CreateValidRequest();
        request.Location = location;

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateCourseAsync(
                Guid.NewGuid(),
                request));
    }

    [Fact]
    public async Task CreateCourseAsync_EndBeforeStart_ThrowsBadRequest()
    {
        await using var context = CreateContext();

        var service = new CourseService(
            context,
            NullLogger<CourseService>.Instance);

        var request = CreateValidRequest();

        request.EndsAtUtc =
            request.StartsAtUtc!.Value.AddHours(-1);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateCourseAsync(
                Guid.NewGuid(),
                request));
    }

    [Fact]
    public async Task CreateCourseAsync_DeadlineAfterStart_ThrowsBadRequest()
    {
        await using var context = CreateContext();

        var service = new CourseService(
            context,
            NullLogger<CourseService>.Instance);

        var request = CreateValidRequest();

        request.RegistrationDeadlineUtc =
            request.StartsAtUtc!.Value.AddDays(1);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateCourseAsync(
                Guid.NewGuid(),
                request));
    }
}