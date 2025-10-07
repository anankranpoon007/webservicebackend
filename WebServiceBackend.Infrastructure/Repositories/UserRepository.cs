using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebServiceBackend.Core.Entities;
using WebServiceBackend.Core.Interfaces;
using WebServiceBackend.Infrastructure.Data;

namespace WebServiceBackend.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserEntity>> GetUsers()
        {
            return await _context.Users
                .Where(u => u.IsActive == "Y")
                .ToListAsync();
        }

        public async Task<UserEntity> FindUserByIdAsync(Guid id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.IsActive == "Y");
        }

        public async Task<UserEntity> FindUserByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive == "Y");
        }

        public async Task<UserEntity> AddUserAsync(UserEntity user)
        {
            user.Id = Guid.NewGuid();
            user.CreateDate = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<UserEntity> UpdateUserAsync(Guid userId, UserEntity user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive == "Y");
            if (existingUser == null) return null;

            existingUser.Username = user.Username;
            existingUser.Password = user.Password;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;
            existingUser.Fullname = user.Fullname;
            existingUser.GroupCode = user.GroupCode;
            existingUser.RoleCode = user.RoleCode;
            existingUser.UpdateBy = user.UpdateBy;
            existingUser.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingUser;
        }

        public async Task<bool> DeletedUserAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteUserAsync(Guid userId, string deletedBy)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive == "Y");
            if (user == null) return false;

            user.IsActive = "N";
            user.DeletedBy = deletedBy;
            user.DeletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UserEntity> UpdateTokenByUsername(string username, string tokenKey, DateTime? lastAccessTokenExpireDate)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive == "Y");

            if (user == null) return null;

            user.LastAccessToken = tokenKey;
            user.LastRefreshTokenExpires = lastAccessTokenExpireDate;
            user.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<List<UserEntity>> GetUsersOlderThenAsync(DateTime cutoffDate)
        {
            return await _context.Users
                .Where(u => u.CreateDate != null && u.CreateDate < cutoffDate && u.IsActive == "Y")
                .ToListAsync();
        }
    }
}
