using CoursePlan.Api.Data;
using CoursePlan.Api.DTOs.Auth;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Interfaces;
using CoursePlan.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CoursePlan.Api.Services;

public class AuthService : IAuthService
{
    private readonly CoursePlanDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        CoursePlanDbContext context,
        IPasswordHasher<User> passwordHasher,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<UserResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Users.AnyAsync(
            u => u.Email == email,
            cancellationToken);

        if (emailExists)
        {
            throw new DuplicateEmailException();
        }

        var user = new User
        {
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            Role = UserRole.Participant,
            CreatedAtUtc = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.GetBaseException() is MySqlException
                  { Number: 1062 })
        {
            throw new DuplicateEmailException();
        }

        _logger.LogInformation(
            "Participant account created. UserId: {UserId}",
            user.Id);

        return MapToUserResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users.SingleOrDefaultAsync(
            u => u.Email == email,
            cancellationToken);

        if (user is null)
        {
            _logger.LogWarning("Login attempt failed.");

            throw new InvalidCredentialsException();
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login attempt failed.");

            throw new InvalidCredentialsException();
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            await _context.SaveChangesAsync(cancellationToken);
        }

        var (token, expiresAtUtc) = _jwtService.GenerateToken(user);

        _logger.LogInformation(
            "User logged in successfully. UserId: {UserId}",
            user.Id);

        return new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            User = MapToUserResponse(user)
        };
    }

    private static UserResponse MapToUserResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString(),
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}

public class DuplicateEmailException : Exception
{
    public DuplicateEmailException()
        : base("An account with this email already exists.")
    {
    }
}

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("Invalid email or password.")
    {
    }
}