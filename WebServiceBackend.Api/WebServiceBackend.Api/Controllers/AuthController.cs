using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebServiceBackend.Core.Dtos.Commons;
using WebServiceBackend.Core.Dtos.Requests;
using WebServiceBackend.Core.Dtos.Responses;
using WebServiceBackend.Core.Interfaces;
using WebServiceBackend.Core.Options;

namespace WebServiceBackend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly JwtConfigurationOptions _jwtOptions;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthController(IOptions<JwtConfigurationOptions> jwtOption, IJwtTokenGenerator jwtTokenGenerator)
        {
            _jwtOptions = jwtOption.Value;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        [HttpPost("login")]
        public IActionResult login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                var badRequestResponse = ResultCommon<UserResponse>.CreateErrorRespone("400", "Bad request", "ข้อมูลไม่ถูกต้องกรุณาตรวจสอบ");
                return BadRequest(badRequestResponse);
            }
            var result = new ResultCommon<LoginResponse>
            {
                TransactionId = Guid.NewGuid().ToString(),
                TransactionDatetime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };
            if (request.Username != "admin01" || request.Password != "password123")
            {
                result.Success = false;
                result.Code = "401";
                result.Message = "Unauthorized";
                result.Description = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
                return Unauthorized();
            }
            var token = _jwtTokenGenerator.GenerateJwtToken(request.Username, out var expiration);

            result.Success = true;
            result.Code = "200";
            result.Message = "Login success";
            result.Description = "เข้าสู่ระบบสำเร็จ";
            result.Item = new LoginResponse { 
                Token = token,
                Expiration = expiration
            };

            return Ok(result);
        }
    }
}
