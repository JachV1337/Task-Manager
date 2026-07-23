using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Services.Entity;

namespace Task_Manager.Infrastructure.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly TaskDatabase _db;
        public UserRepository(TaskDatabase db) 
        {
            _db = db;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            var user = await _db.GetUsers().FirstOrDefaultAsync(u => u.Email == email);
            if (user is not null)
            {
                return MapToModel(user);
            }
            return null;
        }
        public async Task AddAsync(User user, CancellationToken ct)
        {
            await _db.AddUser(MapToEntity(user));
        }
        private User MapToModel(UserEntity entity)
        {
            return new User
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                PasswordHash = entity.PasswordHash,
                RoleId = entity.RoleId,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
        private UserEntity MapToEntity(User user)
        {
            return new UserEntity
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                RoleId = user.RoleId,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}
