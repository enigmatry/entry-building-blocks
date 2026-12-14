using Enigmatry.Entry.HealthChecks.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.HealthChecks.Tests;

[Category("unit")]
public class HealthCheckTokenMiddlewareFixture
{
    private const string RequiredToken = "123456";

    [TestCase("?token=123456", true, StatusCodes.Status200OK)]
    [TestCase("?token=abcdef", false, StatusCodes.Status401Unauthorized)]
    [TestCase("?token=1234567", false, StatusCodes.Status401Unauthorized)]
    [TestCase("", false, StatusCodes.Status401Unauthorized)]
    public async Task InvokeAsync_CallsNextOnlyForTheRequiredToken(string queryString, bool expectedNextCalled, int expectedStatusCode)
    {
        var nextCalled = false;
        var middleware = new HealthCheckTokenMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, RequiredToken, NullLogger<HealthCheckTokenMiddleware>.Instance);
        var context = new DefaultHttpContext { Request = { QueryString = new QueryString(queryString) } };

        await middleware.InvokeAsync(context);

        nextCalled.ShouldBe(expectedNextCalled);
        context.Response.StatusCode.ShouldBe(expectedStatusCode);
    }
}
