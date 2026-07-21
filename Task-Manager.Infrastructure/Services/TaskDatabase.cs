using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Model;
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

            await _db.CreateTableAsync<TaskEntity>();
        }
        public Task<TaskEntity?> GetById(int id)
        {
            return _db.Table<TaskEntity>()
                      .FirstOrDefaultAsync(x => x.id == id);
        }

        public Task<List<TaskEntity>> GetTasks()
            => _db.Table<TaskEntity>().ToListAsync();

        public Task<int> Add(TaskEntity item)
            => _db.InsertAsync(item);

        public Task<int> Update(TaskEntity item)
            => _db.UpdateAsync(item);

        public Task<int> Delete(TaskEntity item)
            => _db.DeleteAsync(item);
    }
}
