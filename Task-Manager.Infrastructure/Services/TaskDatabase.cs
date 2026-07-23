using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Services.Entity;
namespace Task_Manager.Infrastructure.Services
{
    public class TaskDatabase
    {
        private SQLiteAsyncConnection _db;
        private readonly string _databasePath;

        public TaskDatabase(string databasePath)
        {
            _databasePath = databasePath;
        }

        public async Task Init()
        {
            if (_db != null) return;

            _db = new SQLiteAsyncConnection(_databasePath);

            await _db.CreateTableAsync<RoleEntity>();
            await _db.CreateTableAsync<UserEntity>();
            await _db.CreateTableAsync<TaskEntity>();

            await SeedRoles();
        }
        public Task<TaskEntity?> GetById(int id, int userId)
        {
            return _db.Table<TaskEntity?>()
                      .FirstOrDefaultAsync(x => x.id == id && x.userId == userId);
        }

        public Task<List<TaskEntity>> GetTasks(int userId)
    => _db.Table<TaskEntity>()
          .Where(t => t.userId == userId)
          .ToListAsync();

        public Task<int> Add(TaskEntity item)
            => _db.InsertAsync(item);

        public Task<int> Update(TaskEntity item)
            => _db.UpdateAsync(item);

        public Task<int> Delete(TaskEntity item)
            => _db.DeleteAsync(item);

        public AsyncTableQuery<UserEntity> GetUsers()
        {
            return _db.Table<UserEntity>();
        }
        public Task<int> AddUser(UserEntity item)
            => _db.InsertAsync(item);

        private async Task SeedRoles()
        {
            var roles = await _db.Table<RoleEntity>().ToListAsync();

            if (!roles.Any())
            {
                await _db.InsertAllAsync(new[]
                {
            new RoleEntity { Name = "Admin" },
            new RoleEntity { Name = "User" }
            });
            }
        }
    }

}
