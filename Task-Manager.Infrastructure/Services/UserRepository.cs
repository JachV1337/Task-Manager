using Microsoft.EntityFrameworkCore;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Data;
using Task_Manager.Infrastructure.Entity;

namespace Task_Manager.Infrastructure.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<User?> GetByEmailAsync(string email)
        {
            var entity = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == email);


            if (entity == null)
                return null;


            return MapToModel(entity);
        }


        public async Task<User?> GetByIdAsync(int id)
        {
            var entity = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user => user.Id == id);

            return entity == null ? null : MapToModel(entity);
        }

        public async Task AddAsync(User user, CancellationToken ct)
        {
            var entity = MapToEntity(user);

            await _context.Users.AddAsync(entity, ct);

            await _context.SaveChangesAsync(ct);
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
                RoleName = entity.Role.Name,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }


        private UserEntity MapToEntity(User user)
        {
            return new UserEntity
            {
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