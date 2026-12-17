using CoursePlan.Api.Enums;
using CoursePlan.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoursePlan.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(CoursePlanDbContext context)
    {
        if (await context.Users.AnyAsync() ||
            await context.Courses.AnyAsync() ||
            await context.Registrations.AnyAsync())
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();
        var now = DateTime.UtcNow;

        var admin = CreateUser(
            "Alex Morgan",
            "admin@example.com",
            UserRole.Administrator,
            passwordHasher);

        var ida = CreateUser(
            "Ida Hansen",
            "ida@example.com",
            UserRole.Instructor,
            passwordHasher);

        var omar = CreateUser(
            "Omar Ali",
            "omar@example.com",
            UserRole.Instructor,
            passwordHasher);

        var nora = CreateUser(
            "Nora Berg",
            "nora@example.com",
            UserRole.Participant,
            passwordHasher);

        var emil = CreateUser(
            "Emil Olsen",
            "emil@example.com",
            UserRole.Participant,
            passwordHasher);

        var sara = CreateUser(
            "Sara Nilsen",
            "sara@example.com",
            UserRole.Participant,
            passwordHasher);

        var jonas = CreateUser(
            "Jonas Lund",
            "jonas@example.com",
            UserRole.Participant,
            passwordHasher);

        var python = CreateCourse(
            ida,
            "PY-101",
            "Introduction to Python",
            "Learn the fundamentals of Python programming.",
            now.Date.AddDays(13).AddHours(9),
            12,
            CourseStatus.Published);

        var sql = CreateCourse(
            omar,
            "SQL-101",
            "Introduction to SQL",
            "Learn relational databases and SQL queries.",
            now.Date.AddDays(14).AddHours(9),
            2,
            CourseStatus.Published);

        var api = CreateCourse(
            ida,
            "API-201",
            "REST API with ASP.NET Core",
            "Build RESTful APIs using ASP.NET Core.",
            now.Date.AddDays(15).AddHours(9),
            10,
            CourseStatus.Draft);

        var git = CreateCourse(
            omar,
            "GIT-101",
            "Git and GitHub",
            "Learn version control and collaboration.",
            now.Date.AddDays(16).AddHours(9),
            8,
            CourseStatus.Cancelled);

        var docker = CreateCourse(
            ida,
            "DOC-101",
            "Docker for Developers",
            "Learn containerization using Docker.",
            now.Date.AddDays(-22).AddHours(9),
            10,
            CourseStatus.Published);

        var security = CreateCourse(
            omar,
            "SEC-201",
            "Web Application Security",
            "Learn authentication and web application security.",
            now.Date.AddDays(19).AddHours(9),
            6,
            CourseStatus.Published);

        security.RegistrationDeadlineUtc = now.AddDays(-1);

        context.Users.AddRange(
            admin, ida, omar, nora, emil, sara, jonas);

        context.Courses.AddRange(
            python, sql, api, git, docker, security);

        context.Registrations.AddRange(
            CreateRegistration(python, nora),
            CreateRegistration(python, emil),
            CreateRegistration(sql, nora),
            CreateRegistration(sql, sara),
            CreateRegistration(security, jonas, true));

        await context.SaveChangesAsync();
    }

    private static User CreateUser(
        string displayName,
        string email,
        UserRole role,
        PasswordHasher<User> passwordHasher)
    {
        var user = new User
        {
            DisplayName = displayName,
            Email = email,
            Role = role,
            CreatedAtUtc = DateTime.UtcNow
        };

        user.PasswordHash = passwordHasher.HashPassword(
            user, "CoursePlan123!");

        return user;
    }

    private static Course CreateCourse(
        User owner,
        string courseCode,
        string title,
        string description,
        DateTime startsAtUtc,
        uint capacity,
        CourseStatus status)
    {
        return new Course
        {
            OwnerUserId = owner.Id,
            CourseCode = courseCode,
            Title = title,
            Description = description,
            Location = "Kristiansand",
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = startsAtUtc.AddHours(4),
            RegistrationDeadlineUtc = startsAtUtc,
            Capacity = capacity,
            Status = status,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static Registration CreateRegistration(
        Course course,
        User participant,
        bool cancelled = false)
    {
        var registeredAtUtc = DateTime.UtcNow.AddDays(-3);

        return new Registration
        {
            CourseId = course.Id,
            ParticipantUserId = participant.Id,
            RegisteredByUserId = participant.Id,
            RegisteredAtUtc = registeredAtUtc,
            RegistrationMethod = RegistrationMethod.Online,
            CancelledAtUtc = cancelled
                ? registeredAtUtc.AddDays(1)
                : null
        };
    }
}