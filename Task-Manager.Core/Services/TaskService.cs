using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Microsoft.Extensions.Logging;
using Task_Manager.Core.Common;

namespace Task_Manager.Core.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repo;
        private readonly ILogger<TaskService> _logger;
        public TaskService(ITaskRepository repo,ILogger<TaskService> logger)
        {
            _repo = repo;
            _logger = logger;
        }
        public async Task<List<TaskItem>> GetAll(CancellationToken token)
        {
            return await _repo.GetAll(token);
        }
        public async Task<Result> Add(TaskItem item)
        {
            var validation = Validator.Validate(item);

            if (!validation.Success)
                return validation;

            _logger.LogInformation("Adding new task: {Title}", item.title);
            await _repo.Add(item);

            return Result.Ok();
        }
        public async Task<Result> Update(TaskItem item)
        {
            var validation = Validator.Validate(item);

            if (!validation.Success)
                return validation;

            var existing = await _repo.GetById(item.id, CancellationToken.None);

            if (existing == null)
                return Result.Fail("Task not found.");

            await _repo.Update(item);

            return Result.Ok();
        }

        public async Task<Result> Delete(TaskItem item)
        {
            if (item == null)
                return Result.Fail("Item not found.");

            await _repo.Delete(item);
            return Result.Ok();
        }
        public async Task<TaskItem?> GetById(int id, CancellationToken token)
        {
            return await _repo.GetById(id, token);
        }
        public async Task<List<TaskItem>> Search(string searchText, string priority, CancellationToken token)
        {
            int priorityInt;
            switch (priority.ToLower())
            {
                case "none":
                    priorityInt = -1;
                    break;
                case "low":
                    priorityInt = 0;
                    break;
                case "medium":
                    priorityInt = 1;
                    break;
                case "high":
                    priorityInt = 2;
                    break;
                default:
                    priorityInt = -1; // Invalid priority
                    break;
            }

            return await _repo.Search(searchText, priorityInt, token);
        }
    }
}
