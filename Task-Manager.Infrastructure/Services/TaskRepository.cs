using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.Infrastructure.Services
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDatabase _db;

        public TaskRepository(TaskDatabase db)
        {
            _db = db;
        }

        public async Task<List<TaskItem>> GetAll(CancellationToken token)
        {
            await _db.Init();
            token.ThrowIfCancellationRequested();
            return await _db.GetTasks();
        }
        public async Task<List<TaskItem>> Search(string searchText,int priority,CancellationToken token)
        {
            await _db.Init();
            token.ThrowIfCancellationRequested();
            var allTasks = await _db.GetTasks();
            Debug.WriteLine($"Searching for tasks with text: {searchText} and priority: {priority}");
            if (priority == -1)
            {
                return allTasks.FindAll(t => t.title.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                return allTasks.FindAll(t => t.title.Contains(searchText, StringComparison.OrdinalIgnoreCase) && t.priority == (PriorityEnum)priority);
            }
            
        }

        public async Task Add(TaskItem item)
        {
            await _db.Init();
            await _db.Add(item);
        }

        public async Task Update(TaskItem item)
        {
            await _db.Init();
            await _db.Update(item);
        }

        public async Task Delete(TaskItem item)
        {
            await _db.Init();
            await _db.Delete(item);
        }


    }
}
