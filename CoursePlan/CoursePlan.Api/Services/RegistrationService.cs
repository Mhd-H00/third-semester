using System.Data;
using CoursePlan.Api.Data;
using CoursePlan.Api.DTOs.Registrations;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Interfaces;
using CoursePlan.Api.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CoursePlan.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly CoursePlanDbContext _context;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(
        CoursePlanDbContext context,
        ILogger<RegistrationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<RegistrationResponse> RegisterAsync(
        Guid courseId,
        Guid participantId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        var course = await GetLockedCourseAsync(
            courseId,
            cancellationToken);

        var participantExists = await _context.Users.AnyAsync(
            user => user.Id == participantId &&
                    user.Role == UserRole.Participant,
            cancellationToken);

        if (!participantExists)
        {
            throw new ForbiddenException(
                "Only participants can register for courses.");
        }

        var now = DateTime.UtcNow;

        if (course.Status != CourseStatus.Published)
        {
            throw new ConflictException(
                "Only published courses are open for registration.");
        }

        if (course.StartsAtUtc <= now)
        {
            throw new ConflictException(
                "The course has already started.");
        }

        if (course.RegistrationDeadlineUtc <= now)
        {
            throw new ConflictException(
                "The registration deadline has passed.");
        }

        var alreadyRegistered = await _context.Registrations.AnyAsync(
            registration =>
                registration.CourseId == courseId &&
                registration.ParticipantUserId == participantId &&
                registration.CancelledAtUtc == null,
            cancellationToken);

        if (alreadyRegistered)
        {
            throw new ConflictException(
                "You already have an active registration for this course.");
        }

        var activeRegistrations =
            await _context.Registrations.CountAsync(
                registration =>
                    registration.CourseId == courseId &&
                    registration.CancelledAtUtc == null,
                cancellationToken);

        if (activeRegistrations >= course.Capacity)
        {
            throw new ConflictException(
                "The course is fully booked.");
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            CourseId = courseId,
            ParticipantUserId = participantId,
            RegisteredByUserId = participantId,
            RegisteredAtUtc = now,
            RegistrationMethod = RegistrationMethod.Online,
            CancelledAtUtc = null,
            OverrideReason = null
        };

        _context.Registrations.Add(registration);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.GetBaseException() is MySqlException
                  { Number: 1062 })
        {
            throw new ConflictException(
                "An active registration already exists.");
        }

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Registration {RegistrationId} created for course {CourseId} by participant {ParticipantId}.",
            registration.Id,
            courseId,
            participantId);

        return MapRegistration(registration, course);
    }

    public async Task<IReadOnlyList<RegistrationResponse>>
        GetMyRegistrationsAsync(
            Guid participantId,
            CancellationToken cancellationToken = default)
    {
        var registrations = await _context.Registrations
            .AsNoTracking()
            .Include(registration => registration.Course)
            .Where(registration =>
                registration.ParticipantUserId == participantId)
            .OrderByDescending(registration =>
                registration.RegisteredAtUtc)
            .ToListAsync(cancellationToken);

        return registrations
            .Select(registration =>
                MapRegistration(registration, registration.Course))
            .ToList();
    }

    public async Task CancelRegistrationAsync(
        Guid registrationId,
        Guid participantId,
        CancellationToken cancellationToken = default)
    {
        var existingRegistration = await _context.Registrations
            .AsNoTracking()
            .SingleOrDefaultAsync(
                registration => registration.Id == registrationId,
                cancellationToken);

        if (existingRegistration is null)
        {
            throw new NotFoundException(
                "Registration not found.");
        }

        if (existingRegistration.ParticipantUserId != participantId)
        {
            throw new ForbiddenException(
                "You do not own this registration.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        await GetLockedCourseAsync(
            existingRegistration.CourseId,
            cancellationToken);

        var registration = await _context.Registrations
            .SingleOrDefaultAsync(
                registration => registration.Id == registrationId,
                cancellationToken);

        if (registration is null)
        {
            throw new NotFoundException(
                "Registration not found.");
        }

        if (registration.ParticipantUserId != participantId)
        {
            throw new ForbiddenException(
                "You do not own this registration.");
        }

        if (registration.CancelledAtUtc is not null)
        {
            throw new ConflictException(
                "The registration has already been cancelled.");
        }

        registration.CancelledAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Registration {RegistrationId} cancelled by participant {ParticipantId}.",
            registrationId,
            participantId);
    }

    private async Task<Course> GetLockedCourseAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var courses = await _context.Courses
            .FromSqlInterpolated(
                $"SELECT * FROM courses WHERE id = {courseId.ToString()} FOR UPDATE")
            .ToListAsync(cancellationToken);

        var course = courses.SingleOrDefault();

        if (course is null)
        {
            throw new NotFoundException(
                "Course not found.");
        }

        return course;
    }

    private static RegistrationResponse MapRegistration(
        Registration registration,
        Course course)
    {
        return new RegistrationResponse
        {
            Id = registration.Id,
            CourseId = course.Id,
            CourseCode = course.CourseCode,
            CourseTitle = course.Title,
            Location = course.Location,
            StartsAtUtc = DateTime.SpecifyKind(
                course.StartsAtUtc,
                DateTimeKind.Utc),
            EndsAtUtc = DateTime.SpecifyKind(
                course.EndsAtUtc,
                DateTimeKind.Utc),
            RegisteredAtUtc = DateTime.SpecifyKind(
                registration.RegisteredAtUtc,
                DateTimeKind.Utc),
            CancelledAtUtc =
                registration.CancelledAtUtc.HasValue
                    ? DateTime.SpecifyKind(
                        registration.CancelledAtUtc.Value,
                        DateTimeKind.Utc)
                    : null,
            RegistrationMethod =
                registration.RegistrationMethod.ToString(),
            Status = registration.CancelledAtUtc is null
                ? "Active"
                : "Cancelled"
        };
    }
}