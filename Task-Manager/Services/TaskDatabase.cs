using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Model;
namespace Task_Manager.Services
{
    public class TaskDatabase
    {
        private SQLiteAsyncConnection _db;

        public async Task Init()
        {
            if (_db != null) return;

            _db = new SQLiteAsyncConnection(
                Path.Combine(FileSystem.AppDataDirectory, "tasks.db"));

            await _db.CreateTableAsync<TaskItem>();

            Console.WriteLine("Tabela utworzona");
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
