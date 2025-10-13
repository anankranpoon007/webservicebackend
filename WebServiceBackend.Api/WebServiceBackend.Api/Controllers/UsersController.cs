using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebServiceBackend.Application.Commands;
using WebServiceBackend.Core.Dtos.Commons;
using WebServiceBackend.Core.Dtos.Requests;
using WebServiceBackend.Core.Dtos.Responses;
using WebServiceBackend.Core.Entities;
using WebServiceBackend.Core.Helpers;

namespace WebServiceBackend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : Controller
    {
        private readonly ISender _sender;

        public UsersController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("add-user")]
        [Authorize]
        public async Task<ActionResult<ResultCommon<UserResponse>>> AddUserAsync([FromBody] AddUserRequest user)
        {
            if (!ModelState.IsValid)
            {
                var badRequestResponse = ResultCommon<UserResponse>.CreateErrorRespone("400", "Bad request", "ข้อมูลไม่ถูกต้องกรุณาตรวจสอบ");
                return BadRequest(badRequestResponse);
            }
            DataMaskingHelper.MaskPersonalData(user);
            var result = await _sender.Send(new AddUserCommand(user));
            var response = ResultCommon<UserResponse>.CreateItemSuccessRespone(new UserResponse { 
                Id = result.Id,
                Username = result.Username, 
                Email = result.Email,
                Phone = result.Phone,
                CreateBy = result.CreateBy,
                GroupCode = result.GroupCode,
                RoleCode = result.RoleCode,
                IsActive = result.IsActive,
                Password = result.Password,
            });
            return Ok(response);
        }
    }
}
