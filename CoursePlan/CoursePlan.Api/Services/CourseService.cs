using System.Data;
using CoursePlan.Api.Data;
using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Interfaces;
using CoursePlan.Api.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CoursePlan.Api.Services;

public class CourseService : ICourseService
{
    private readonly CoursePlanDbContext _context;
    private readonly ILogger<CourseService> _logger;

    public CourseService(
        CoursePlanDbContext context,
        ILogger<CourseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CourseResponse>> GetCoursesAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c =>
                c.Status == CourseStatus.Published &&
                c.StartsAtUtc > now)
            .OrderBy(c => c.StartsAtUtc)
            .Select(c => new
            {
                Course = c,
                ActiveRegistrations = c.Registrations.Count(
                    r => r.CancelledAtUtc == null)
            })
            .ToListAsync(cancellationToken);

        return courses
            .Select(c => MapToCourseResponse(
                c.Course,
                c.ActiveRegistrations))
            .ToList();
    }

    public async Task<CourseDetailsResponse> GetCourseByIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Where(c =>
                c.Id == courseId &&
                c.Status == CourseStatus.Published)
            .Select(c => new
            {
                Course = c,
                InstructorName = c.Owner.DisplayName,
                ActiveRegistrations = c.Registrations.Count(
                    r => r.CancelledAtUtc == null)
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (course is null)
        {
            throw new NotFoundException("Course was not found.");
        }

        return MapToCourseDetailsResponse(
            course.Course,
            course.InstructorName,
            course.ActiveRegistrations);
    }

    public async Task<CourseDetailsResponse> CreateCourseAsync(
        Guid instructorId,
        CreateCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCourse(
            request.Title,
            request.Location,
            request.StartsAtUtc,
            request.EndsAtUtc,
            request.RegistrationDeadlineUtc,
            request.Capacity);

        var instructor = await _context.Users
            .SingleOrDefaultAsync(
                u => u.Id == instructorId &&
                     u.Role == UserRole.Instructor,
                cancellationToken);

        if (instructor is null)
        {
            throw new ForbiddenException(
                "Only instructors can create courses.");
        }

        var courseCode = NormalizeCourseCode(request.CourseCode);

        await EnsureUniqueCourseCodeAsync(
            courseCode,
            null,
            cancellationToken);

        var now = DateTime.UtcNow;

        var course = new Course
        {
            OwnerUserId = instructorId,
            CourseCode = courseCode,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Location = request.Location.Trim(),
            StartsAtUtc = ToUtc(request.StartsAtUtc!.Value),
            EndsAtUtc = ToUtc(request.EndsAtUtc!.Value),
            RegistrationDeadlineUtc = ToUtc(
                request.RegistrationDeadlineUtc ??
                request.StartsAtUtc.Value),
            Capacity = (uint)request.Capacity,
            Status = request.Status,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _context.Courses.Add(course);

        await SaveCourseChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Course created. CourseId: {CourseId}, InstructorId: {InstructorId}",
            course.Id,
            instructorId);

        return MapToCourseDetailsResponse(
            course,
            instructor.DisplayName,
            0);
    }

    public async Task<CourseDetailsResponse> UpdateCourseAsync(
        Guid courseId,
        Guid instructorId,
        UpdateCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCourse(
            request.Title,
            request.Location,
            request.StartsAtUtc,
            request.EndsAtUtc,
            request.RegistrationDeadlineUtc,
            request.Capacity);

        if (request.Status is null)
        {
            throw new BadRequestException(
                "Course status is required.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        var course = await GetLockedCourseAsync(
            courseId,
            cancellationToken);

        EnsureCourseOwner(course, instructorId);

        var activeRegistrations = await _context.Registrations
            .CountAsync(
                r => r.CourseId == courseId &&
                     r.CancelledAtUtc == null,
                cancellationToken);

        if (request.Capacity < activeRegistrations)
        {
            throw new ConflictException(
                "Capacity cannot be lower than the number of active registrations.");
        }

        var courseCode = NormalizeCourseCode(request.CourseCode);

        await EnsureUniqueCourseCodeAsync(
            courseCode,
            courseId,
            cancellationToken);

        course.CourseCode = courseCode;
        course.Title = request.Title.Trim();
        course.Description = request.Description.Trim();
        course.Location = request.Location.Trim();
        course.StartsAtUtc = ToUtc(request.StartsAtUtc!.Value);
        course.EndsAtUtc = ToUtc(request.EndsAtUtc!.Value);
        course.RegistrationDeadlineUtc = ToUtc(
            request.RegistrationDeadlineUtc ??
            request.StartsAtUtc.Value);
        course.Capacity = (uint)request.Capacity;
        course.Status = request.Status.Value;
        course.UpdatedAtUtc = DateTime.UtcNow;

        var instructorName = await _context.Users
            .Where(u => u.Id == instructorId)
            .Select(u => u.DisplayName)
            .SingleAsync(cancellationToken);

        await SaveCourseChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Course updated. CourseId: {CourseId}, InstructorId: {InstructorId}",
            courseId,
            instructorId);

        return MapToCourseDetailsResponse(
            course,
            instructorName,
            activeRegistrations);
    }

    public async Task DeleteCourseAsync(
        Guid courseId,
        Guid instructorId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        var course = await GetLockedCourseAsync(
            courseId,
            cancellationToken);

        EnsureCourseOwner(course, instructorId);

        var hasActiveRegistrations = await _context.Registrations
            .AnyAsync(
                r => r.CourseId == courseId &&
                     r.CancelledAtUtc == null,
                cancellationToken);

        if (hasActiveRegistrations)
        {
            throw new ConflictException(
                "A course with active registrations cannot be deleted.");
        }

        var cancelledRegistrations = await _context.Registrations
            .Where(r =>
                r.CourseId == courseId &&
                r.CancelledAtUtc != null)
            .ToListAsync(cancellationToken);

        _context.Registrations.RemoveRange(
            cancelledRegistrations);

        await _context.SaveChangesAsync(cancellationToken);

        _context.Courses.Remove(course);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Course deleted. CourseId: {CourseId}, InstructorId: {InstructorId}",
            courseId,
            instructorId);
    }

    private async Task<Course> GetLockedCourseAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var courses = await _context.Courses
            .FromSqlInterpolated(
                $"SELECT * FROM courses WHERE id = {courseId.ToString()} FOR UPDATE")
            .ToListAsync(cancellationToken);

        return courses.SingleOrDefault()
            ?? throw new NotFoundException("Course was not found.");
    }

    private static void EnsureCourseOwner(
        Course course,
        Guid instructorId)
    {
        if (course.OwnerUserId != instructorId)
        {
            throw new ForbiddenException(
                "You do not own this course.");
        }
    }

    private async Task EnsureUniqueCourseCodeAsync(
        string courseCode,
        Guid? excludedCourseId,
        CancellationToken cancellationToken)
    {
        var exists = await _context.Courses.AnyAsync(
            c => c.CourseCode == courseCode &&
                 (!excludedCourseId.HasValue ||
                  c.Id != excludedCourseId.Value),
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A course with this course code already exists.");
        }
    }

    private async Task SaveCourseChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.GetBaseException() is MySqlException
                  { Number: 1062 })
        {
            throw new ConflictException(
                "A course with this course code already exists.");
        }
    }

    private static string NormalizeCourseCode(string courseCode)
    {
        return courseCode.Trim().ToUpperInvariant();
    }

    private static DateTime ToUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
    }

    private static void ValidateCourse(
        string title,
        string location,
        DateTime? startsAtUtc,
        DateTime? endsAtUtc,
        DateTime? registrationDeadlineUtc,
        int capacity)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new BadRequestException(
                "Course title is required.");
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            throw new BadRequestException(
                "Course location is required.");
        }

        if (capacity < 1)
        {
            throw new BadRequestException(
                "Course capacity must be at least one.");
        }

        if (!startsAtUtc.HasValue || !endsAtUtc.HasValue)
        {
            throw new BadRequestException(
                "Course start and end dates are required.");
        }

        var start = ToUtc(startsAtUtc.Value);
        var end = ToUtc(endsAtUtc.Value);

        if (end <= start)
        {
            throw new BadRequestException(
                "Course end date must be after the start date.");
        }

        if (registrationDeadlineUtc.HasValue &&
            ToUtc(registrationDeadlineUtc.Value) > start)
        {
            throw new BadRequestException(
                "Registration deadline cannot be after the course start date.");
        }
    }

    private static CourseResponse MapToCourseResponse(
        Course course,
        int activeRegistrations)
    {
        return new CourseResponse
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            Title = course.Title,
            Location = course.Location,
            StartsAtUtc = ToUtc(course.StartsAtUtc),
            EndsAtUtc = ToUtc(course.EndsAtUtc),
            RegistrationDeadlineUtc = ToUtc(
                course.RegistrationDeadlineUtc),
            Capacity = course.Capacity,
            ActiveRegistrations = activeRegistrations,
            AvailableSpots = Math.Max(
                0L,
                (long)course.Capacity - activeRegistrations),
            Status = course.Status.ToString()
        };
    }

    private static CourseDetailsResponse MapToCourseDetailsResponse(
        Course course,
        string instructorName,
        int activeRegistrations)
    {
        var now = DateTime.UtcNow;

        return new CourseDetailsResponse
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            Title = course.Title,
            Description = course.Description,
            Location = course.Location,
            StartsAtUtc = ToUtc(course.StartsAtUtc),
            EndsAtUtc = ToUtc(course.EndsAtUtc),
            RegistrationDeadlineUtc = ToUtc(
                course.RegistrationDeadlineUtc),
            Capacity = course.Capacity,
            ActiveRegistrations = activeRegistrations,
            AvailableSpots = Math.Max(
                0L,
                (long)course.Capacity - activeRegistrations),
            Status = course.Status.ToString(),
            InstructorName = instructorName,
            CreatedAtUtc = ToUtc(course.CreatedAtUtc),
            UpdatedAtUtc = ToUtc(course.UpdatedAtUtc),
            IsRegistrationOpen =
                course.Status == CourseStatus.Published &&
                course.StartsAtUtc > now &&
                course.RegistrationDeadlineUtc > now &&
                activeRegistrations < course.Capacity
        };
    }
}