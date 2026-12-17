using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using CoursePlan.Api.Enums;
using CoursePlan.Api.Models;
using CoursePlan.Api.Services;
using CoursePlan.Api.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace CoursePlan.Tests.UnitTests;

public class JwtServiceTests
{
    private readonly JwtSettings _settings;
    private readonly JwtService _jwtService;

    public JwtServiceTests()
    {
        _settings = new JwtSettings
        {
            Key = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64)),
            Issuer = "CoursePlan.Test",
            Audience = "CoursePlan.TestClient",
            ExpirationMinutes = 60
        };

        _jwtService = new JwtService(
            Options.Create(_settings));
    }

    [Fact]
    public void GenerateToken_ValidUser_ReturnsValidSignedToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "participant@example.com",
            DisplayName = "Test Participant",
            Role = UserRole.Participant
        };

        var (token, expiresAtUtc) =
            _jwtService.GenerateToken(user);

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        var validationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _settings.Issuer,
                ValidAudience = _settings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(_settings.Key)),
                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },
                ClockSkew = TimeSpan.Zero
            };

        var principal = handler.ValidateToken(
            token,
            validationParameters,
            out _);

        Assert.Equal(
            user.Id.ToString(),
            principal.FindFirst("sub")?.Value);

        Assert.Equal(
            UserRole.Participant.ToString(),
            principal.FindFirst("role")?.Value);

        Assert.True(expiresAtUtc > DateTime.UtcNow);
    }

    [Fact]
    public void GenerateToken_DifferentSigningKey_RejectsToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "participant@example.com",
            DisplayName = "Test Participant",
            Role = UserRole.Participant
        };

        var (token, _) = _jwtService.GenerateToken(user);

        var handler = new JwtSecurityTokenHandler();

        var validationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _settings.Issuer,
                ValidAudience = _settings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(
                    RandomNumberGenerator.GetBytes(64)),
                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },
                ClockSkew = TimeSpan.Zero
            };

        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(
                token,
                validationParameters,
                out _));
    }
}