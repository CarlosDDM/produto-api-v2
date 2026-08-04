using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Gestao.API.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "Basic";

        private readonly IConfiguration _configuration;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            _configuration = configuration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string? header = Request.Headers.Authorization;

            if (string.IsNullOrEmpty(header) ||
                !header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(AuthenticateResult.Fail("Unauthorized"));

            string credencialTexto;
            try
            {
                credencialTexto = Encoding.UTF8.GetString(
                    Convert.FromBase64String(header["Basic ".Length..]));
            }
            catch (FormatException)
            {
                return Task.FromResult(AuthenticateResult.Fail("Unauthorized"));
            }

            var separador = credencialTexto.IndexOf(':');
            if (separador < 0)
                return Task.FromResult(AuthenticateResult.Fail("Unauthorized"));

            var usuario = credencialTexto[..separador];
            var senha = credencialTexto[(separador + 1)..];

            if (usuario != _configuration["BasicAuth:User"] ||
                senha != _configuration["BasicAuth:Pass"])
                return Task.FromResult(AuthenticateResult.Fail("Authentication failed"));

            var identidade = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, usuario)], Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identidade), Scheme.Name)));
        }
    }
}
