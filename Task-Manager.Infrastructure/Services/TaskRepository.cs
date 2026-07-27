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

        public async Task<List<TaskItem>> GetAll(CancellationToken token, int userId)
        {
            await _db.Init();
            token.ThrowIfCancellationRequested();
            var collectionDB = await _db.GetTasks(userId);
            var collectionModel = new List<TaskItem>();
            foreach (var item in collectionDB)
            {
                collectionModel.Add(new TaskItem
                {
                    id = item.id,
                    title = item.title,
                    description = item.description,
                    dueDate = item.dueDate,
                    priority = item.priority,
                    isCompleted = item.isCompleted
                });
            }
            return collectionModel;
        }
        public async Task<List<TaskItem>> Search(string searchText,int priority,CancellationToken token,int userId)
        {
            await _db.Init();
            token.ThrowIfCancellationRequested();
            var allTasks = await _db.GetTasks(userId);
            var collectionDB = new List<TaskEntity>();
            Debug.WriteLine($"Searching for tasks with text: {searchText} and priority: {priority}");
            if (priority == -1 && searchText is not null)
            {
                collectionDB = allTasks.FindAll(t => t.title.Contains(searchText, StringComparison.OrdinalIgnoreCase) && t.userId == userId);
            }
            else if(priority > -1 &&  searchText is not null)
            {
                collectionDB = allTasks.FindAll(t => t.title.Contains(searchText, StringComparison.OrdinalIgnoreCase) && t.priority == (PriorityEnum)priority && t.userId == userId);
            }
            else if(priority > -1)
            {
                collectionDB = allTasks.FindAll(t => t.priority == (PriorityEnum)priority && t.userId == userId);
            }
            else
            {
                 collectionDB = allTasks;
            }
            var collectionModel = new List<TaskItem>();
            if (collectionDB is not null)
            {
                foreach (var item in collectionDB)
                {
                    collectionModel.Add(new TaskItem
                    {
                        id = item.id,
                        title = item.title,
                        description = item.description,
                        dueDate = item.dueDate,
                        priority = item.priority,
                        isCompleted = item.isCompleted
                    });
                }
            }
            return collectionModel;
        }

        public async Task Add(TaskItem item, int id)
        {
            await _db.Init();
            var taskMap = new TaskEntity
            {
                id = item.id,
                title = item.title,
                description = item.description,
                dueDate = item.dueDate,
                priority = item.priority,
                userId = id,
                isCompleted = item.isCompleted
            }; 
            await _db.Add(taskMap);
            item.id = taskMap.id;
        }
        public async Task<TaskItem?> GetById(int id, CancellationToken token, int userId)
        {
            await _db.Init();
            token.ThrowIfCancellationRequested();
            var taskEntity = await _db.GetById(id, userId);
            if (taskEntity is null)
                return null;
            return new TaskItem
            {
                id = taskEntity.id,
                title = taskEntity.title,
                description = taskEntity.description,
                dueDate = taskEntity.dueDate,
                priority = taskEntity.priority,
                isCompleted = taskEntity.isCompleted
            };
        }   

        public async Task Update(TaskItem item, int userId)
        {
            await _db.Init();
            var taskMap = new TaskEntity
            {
                id = item.id,
                title = item.title,
                description = item.description,
                dueDate = item.dueDate,
                priority = item.priority,
                isCompleted = item.isCompleted,
                userId = userId
            };
            await _db.Update(taskMap);
        }

        public async Task Delete(TaskItem item)
        {
            await _db.Init();
            var taskMap = new TaskEntity
            {
                id = item.id,
                title = item.title,
                description = item.description,
                dueDate = item.dueDate,
                priority = item.priority,
                isCompleted = item.isCompleted
            };
            await _db.Delete(taskMap);
        }


    }
}
