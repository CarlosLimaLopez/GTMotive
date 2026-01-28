using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure
{
    /// <summary>
    /// Provides a test implementation of an authentication handler that issues a fixed authenticated user for testing
    /// purposes.
    /// </summary>
    /// <remarks>This handler is intended for use in testing scenarios where authentication needs to be
    /// simulated. It always authenticates requests as a user with the name "Test user" and the authentication type
    /// "Test". This class is not intended for use in production environments.</remarks>
    /// <param name="options">The options monitor used to access authentication scheme options.</param>
    /// <param name="logger">The logger factory used to create loggers for the authentication handler.</param>
    /// <param name="encoder">The URL encoder used to encode components of the authentication process.</param>
    internal sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] { new Claim(ClaimTypes.Name, "Test user") };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Test");

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
