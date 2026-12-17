using CoursePlan.Api.Models;

namespace CoursePlan.Api.Interfaces;

public interface IJwtService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(User user);
}