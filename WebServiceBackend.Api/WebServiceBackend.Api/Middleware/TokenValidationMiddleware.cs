using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebServiceBackend.Application.Queries;
using WebServiceBackend.Core.Options;

namespace WebServiceBackend.Api.Middleware
{
    public class TokenValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _secretKey;
        private readonly IServiceProvider _serviceProvider;
        private readonly JwtConfigurationOptions _jwtOptions;
        private readonly IMediator _mediator;
        public TokenValidationMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            IOptions<JwtConfigurationOptions> jwtOption,
            IServiceProvider serviceProvider,
            IMediator mediator
        )
        { 
            _next = next;
            _jwtOptions = jwtOption.Value;
            _secretKey = _jwtOptions.SecretKey ?? throw new ArgumentNullException(nameof(_jwtOptions.SecretKey));
            _serviceProvider = serviceProvider;
            _mediator = mediator;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var accessToken = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ","");
            if (!string.IsNullOrEmpty(accessToken)) 
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_secretKey);
                try {

                }
                catch (SecurityTokenExpiredException) {
                    var newAccessToken = await TryRefreshTokenAsync(accessToken);
                }
            }
        }
        private async Task<string> TryRefreshTokenAsync(string expiredToken)
        { 
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(expiredToken);
            var username = jwtToken.Claims.FirstOrDefault(x => x.Type == "unique_name")?.Value ?? jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name)?.Value ?? jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;

            if (!string.IsNullOrEmpty(username))
                throw new SecurityTokenException("Missing username in expired token");

            
            using var scope = _serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var user = await mediator.Send(new GetUserByUsernameQuery(username));

            if (user == null)
                throw new SecurityTokenException("User not found");

            if (!_jwtOptions.AutoRenew)
                throw new SecurityTokenException("การต่ออายุ Token ไม่อนุญาติให้ทำเนื่องจากการตั้งค่า");

            var key = Encoding.ASCII.GetBytes(_secretKey);
            var claims = new List<Claim> { 
                new Claim(ClaimTypes.Name, user.Username)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var newToken = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(newToken);
        }
    }
}
