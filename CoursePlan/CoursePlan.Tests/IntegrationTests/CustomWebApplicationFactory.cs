using System.Security.Cryptography;
using CoursePlan.Api.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CoursePlan.Tests.IntegrationTests;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _jwtKey =
        Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["environment"] = "Testing",
                    ["Jwt:Key"] = _jwtKey,
                    ["Jwt:Issuer"] = "CoursePlan.Test",
                    ["Jwt:Audience"] = "CoursePlan.TestClient",
                    ["Jwt:ExpirationMinutes"] = "60",
                    ["ConnectionStrings:DefaultConnection"] =
                        "Server=127.0.0.1;Port=1;Database=course_plan_test;User=test;Password=test;Connection Timeout=1;"
                });
        });

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ICourseService>();

            services.AddScoped<ICourseService, TestCourseService>();
        });
    }
}