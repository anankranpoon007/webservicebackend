using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Entities;
using WebServiceBackend.Core.Interfaces;

namespace WebServiceBackend.Application.Queries
{

    public record GetUserByUsernameQuery(string? username) : IRequest<UserEntity>;
    public class GetUserByUsernameQueryHandler(IUserRepository user) : IRequestHandler<GetUserByUsernameQuery, UserEntity>
    {
        public async Task<UserEntity> Handle(GetUserByUsernameQuery request, CancellationToken token)
        {
            return await user.FindUserByUsernameAsync(request.username);
        }
    }
}
