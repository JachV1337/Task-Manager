using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;

namespace Task_Manager.Tests;

public class FakeTaskRepository : ITaskRepository
{
    public List<TaskItem> Tasks { get; set; } = new();


    public Task Add(TaskItem item)
    {
        Tasks.Add(item);

        return Task.CompletedTask;
    }


    public Task<List<TaskItem>> GetAll(CancellationToken token)
    {
        return Task.FromResult(Tasks);
    }


    public Task Update(TaskItem item)
    {
        var existing = Tasks.FirstOrDefault(x => x.id == item.id);

        if (existing != null)
        {
            existing.title = item.title;
            existing.description = item.description;
            existing.priority = item.priority;
            existing.dueDate = item.dueDate;
        }

        return Task.CompletedTask;
    }
    public Task<TaskItem?> GetById(int id, CancellationToken token)
    {
        var item = Tasks.FirstOrDefault(x => x.id == id);
        return Task.FromResult(item);
    }


    public Task Delete(TaskItem item)
    {
        Tasks.Remove(item);

        return Task.CompletedTask;
    }
    public Task<List<TaskItem>> Search(string searchText, int priorityInt, CancellationToken token)
    {
        var result = Tasks
        .FindAll(x => x.title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
        .ToList();

        return Task.FromResult(result);
    }
}