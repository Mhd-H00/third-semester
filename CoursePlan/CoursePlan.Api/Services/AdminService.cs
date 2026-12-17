using System.Data;
using CoursePlan.Api.Data;
using CoursePlan.Api.DTOs.Admin;
using CoursePlan.Api.DTOs.Courses;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Interfaces;
using CoursePlan.Api.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CoursePlan.Api.Services;

public class AdminService : IAdminService
{
    private readonly CoursePlanDbContext _context;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        CoursePlanDbContext context,
        ILogger<AdminService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AdminUserResponse>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await _context.Users
            .AsNoTracking()
            .OrderBy(user => user.DisplayName)
            .ToListAsync(cancellationToken);

        return users.Select(user => new AdminUserResponse
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString(),
            CreatedAtUtc = ToUtc(user.CreatedAtUtc)
        }).ToList();
    }

    public async Task<IReadOnlyList<CourseDetailsResponse>> GetCoursesAsync(
        CancellationToken cancellationToken = default)
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .OrderBy(course => course.StartsAtUtc)
            .Select(course => new
            {
                Course = course,
                InstructorName = course.Owner.DisplayName,
                ActiveRegistrations = course.Registrations.Count(
                    registration =>
                        registration.CancelledAtUtc == null)
            })
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;

        return courses.Select(item => new CourseDetailsResponse
        {
            Id = item.Course.Id,
            CourseCode = item.Course.CourseCode,
            Title = item.Course.Title,
            Description = item.Course.Description,
            Location = item.Course.Location,
            InstructorName = item.InstructorName,
            StartsAtUtc = ToUtc(item.Course.StartsAtUtc),
            EndsAtUtc = ToUtc(item.Course.EndsAtUtc),
            RegistrationDeadlineUtc =
                ToUtc(item.Course.RegistrationDeadlineUtc),
            Capacity = item.Course.Capacity,
            ActiveRegistrations = item.ActiveRegistrations,
            AvailableSpots = Math.Max(
                0L,
                (long)item.Course.Capacity -
                item.ActiveRegistrations),
            Status = item.Course.Status.ToString(),
            CreatedAtUtc = ToUtc(item.Course.CreatedAtUtc),
            UpdatedAtUtc = ToUtc(item.Course.UpdatedAtUtc),
            IsRegistrationOpen =
                item.Course.Status == CourseStatus.Published &&
                item.Course.StartsAtUtc > now &&
                item.Course.RegistrationDeadlineUtc > now &&
                item.ActiveRegistrations < item.Course.Capacity
        }).ToList();
    }

    public async Task<IReadOnlyList<AdminRegistrationResponse>>
        GetCourseRegistrationsAsync(
            Guid courseId,
            CancellationToken cancellationToken = default)
    {
        var courseExists = await _context.Courses.AnyAsync(
            course => course.Id == courseId,
            cancellationToken);

        if (!courseExists)
        {
            throw new NotFoundException("Course not found.");
        }

        var registrations = await _context.Registrations
            .AsNoTracking()
            .Include(registration => registration.Course)
            .Include(registration => registration.Participant)
            .Include(registration => registration.RegisteredByUser)
            .Where(registration =>
                registration.CourseId == courseId)
            .OrderByDescending(registration =>
                registration.RegisteredAtUtc)
            .ToListAsync(cancellationToken);

        return registrations.Select(registration =>
            MapRegistration(
                registration,
                registration.Course,
                registration.Participant,
                registration.RegisteredByUser))
            .ToList();
    }

    public async Task<AdminRegistrationResponse>
        RegisterParticipantAsync(
            Guid courseId,
            Guid administratorId,
            ManualRegistrationRequest request,
            CancellationToken cancellationToken = default)
    {
        var administrator = await GetAdministratorAsync(
            administratorId,
            cancellationToken);

        if (!request.ParticipantUserId.HasValue ||
            request.ParticipantUserId.Value == Guid.Empty)
        {
            throw new BadRequestException(
                "A valid participant ID is required.");
        }

        var overrideReason = request.OverrideReason?.Trim()
                             ?? string.Empty;

        if (overrideReason.Length < 5 ||
            overrideReason.Length > 500)
        {
            throw new BadRequestException(
                "The override reason must contain between 5 and 500 characters.");
        }

        var participantId = request.ParticipantUserId.Value;

        var participant = await _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user => user.Id == participantId,
                cancellationToken);

        if (participant is null)
        {
            throw new NotFoundException(
                "Participant not found.");
        }

        if (participant.Role != UserRole.Participant)
        {
            throw new BadRequestException(
                "Only users with the Participant role can be registered.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        var course = await GetLockedCourseAsync(
            courseId,
            cancellationToken);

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

        var alreadyRegistered =
            await _context.Registrations.AnyAsync(
                registration =>
                    registration.CourseId == courseId &&
                    registration.ParticipantUserId == participantId &&
                    registration.CancelledAtUtc == null,
                cancellationToken);

        if (alreadyRegistered)
        {
            throw new ConflictException(
                "The participant already has an active registration for this course.");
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
            RegisteredByUserId = administratorId,
            RegisteredAtUtc = now,
            CancelledAtUtc = null,
            RegistrationMethod = RegistrationMethod.Manual,
            OverrideReason = overrideReason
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
            "Administrator {AdministratorId} created manual registration {RegistrationId} for participant {ParticipantId} and course {CourseId}.",
            administratorId,
            registration.Id,
            participantId,
            courseId);

        return MapRegistration(
            registration,
            course,
            participant,
            administrator);
    }

    public async Task CancelRegistrationAsync(
        Guid registrationId,
        Guid administratorId,
        CancellationToken cancellationToken = default)
    {
        await GetAdministratorAsync(
            administratorId,
            cancellationToken);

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

        if (registration.CancelledAtUtc is not null)
        {
            throw new ConflictException(
                "The registration has already been cancelled.");
        }

        registration.CancelledAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Administrator {AdministratorId} cancelled registration {RegistrationId} for participant {ParticipantId}.",
            administratorId,
            registrationId,
            registration.ParticipantUserId);
    }

    private async Task<User> GetAdministratorAsync(
        Guid administratorId,
        CancellationToken cancellationToken)
    {
        var administrator = await _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user =>
                    user.Id == administratorId &&
                    user.Role == UserRole.Administrator,
                cancellationToken);

        if (administrator is null)
        {
            throw new ForbiddenException(
                "Administrator access is required.");
        }

        return administrator;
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

    private static AdminRegistrationResponse MapRegistration(
        Registration registration,
        Course course,
        User participant,
        User registeredBy)
    {
        return new AdminRegistrationResponse
        {
            Id = registration.Id,
            CourseId = course.Id,
            CourseCode = course.CourseCode,
            CourseTitle = course.Title,
            Location = course.Location,
            StartsAtUtc = ToUtc(course.StartsAtUtc),
            EndsAtUtc = ToUtc(course.EndsAtUtc),
            RegisteredAtUtc = ToUtc(registration.RegisteredAtUtc),
            CancelledAtUtc = registration.CancelledAtUtc.HasValue
                ? ToUtc(registration.CancelledAtUtc.Value)
                : null,
            RegistrationMethod =
                registration.RegistrationMethod.ToString(),
            Status = registration.CancelledAtUtc is null
                ? "Active"
                : "Cancelled",
            ParticipantUserId = participant.Id,
            ParticipantName = participant.DisplayName,
            ParticipantEmail = participant.Email,
            RegisteredByUserId = registeredBy.Id,
            RegisteredByName = registeredBy.DisplayName,
            OverrideReason = registration.OverrideReason
        };
    }

    private static DateTime ToUtc(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}