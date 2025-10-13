using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Interfaces;
using WebServiceBackend.Core.Options;

namespace WebServiceBackend.Core.Helpers
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtConfigurationOptions _configuration;
        private readonly AppSettingOptions _appSettingOptions;

        public JwtTokenGenerator(IOptions<JwtConfigurationOptions> jwtOptions, IOptions<AppSettingOptions> options)
        { 
            _configuration = jwtOptions.Value;
            _appSettingOptions = options.Value;
        }
        public string GenerateJwtToken(string username, out DateTime expiration)
        {
            var key = Encoding.UTF8.GetBytes(_configuration.SecretKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            var timeZoneId = _appSettingOptions.TimeZoneId ?? "UTC";
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var expiresTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow.AddMinutes(1), timeZone);
            expiresTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow.AddMinutes(5), timeZone);

            var tokenDescriptor = new SecurityTokenDescriptor 
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[] { 
                    new Claim(ClaimTypes.Name, username)
                }),
                Expires = expiresTime,
                Issuer = _configuration.Issuer,
                Audience = _configuration.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            expiration = tokenDescriptor.Expires!.Value;
            return tokenHandler.WriteToken(token);
        }
    }
}
