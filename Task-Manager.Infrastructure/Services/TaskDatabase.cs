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

            await _db.CreateTableAsync<TaskItem>();
        }

        public Task<List<TaskItem>> GetTasks()
            => _db.Table<TaskItem>().ToListAsync();

        public Task<int> Add(TaskItem item)
            => _db.InsertAsync(item);

        public Task<int> Update(TaskItem item)
            => _db.UpdateAsync(item);

        public Task<int> Delete(TaskItem item)
            => _db.DeleteAsync(item);
    }
}
