using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Entities;

namespace WebServiceBackend.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserEntity>> GetUsers();
        Task<UserEntity> FindUserByIdAsync(Guid id);
        Task<UserEntity> FindUserByUsernameAsync(string username);
        Task<UserEntity> AddUserAsync(UserEntity user);
        Task<UserEntity> UpdateUserAsync(Guid userId, UserEntity user);
        Task<bool> DeletedUserAsync(Guid userId);
        Task<bool> SoftDeleteUserAsync(Guid userId, string DeletedBy);
        Task<UserEntity> UpdateTokenByUsername(string username, string tokenKey, DateTime? LastAccessTokenExpireDate);
        Task<List<UserEntity>> GetUsersOlderThenAsync(DateTime cutoffDate);

    }
}
