using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Dtos.Requests;
using WebServiceBackend.Core.Entities;
using WebServiceBackend.Core.Interfaces;

namespace WebServiceBackend.Application.Commands
{
    public record AddUserCommand(AddUserRequest user) : IRequest<UserEntity>;
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, UserEntity>
    {
        private readonly IUserRepository _userRepository;
        public AddUserCommandHandler(IUserRepository userRepository) 
        { 
            _userRepository = userRepository;
        }
        public async Task<UserEntity> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var userRequest = request.user;
            var user = new UserEntity
                {
                    Username = userRequest.Username,
                    Password = userRequest.Password,
                    Email = userRequest.Email,
                    Phone = userRequest.Phone,
                    Fullname = userRequest.Fullname,
                    GroupCode = userRequest.GroupCode,
                    RoleCode = userRequest.RoleCode,
                    CreateBy = userRequest.CreateBy,
                    IsActive = userRequest.IsActive,
            };
            return await _userRepository.AddUserAsync(user);
        }
    }

}
