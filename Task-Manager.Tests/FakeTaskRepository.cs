using Task_Manager.Core.Common;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;

namespace Task_Manager.Tests;

public class FakeTaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public Task<List<TaskItem>> GetAll(
        CancellationToken token,
        int userId)
    {
        return Task.FromResult(
            _tasks.Where(t => t.UserId == userId).ToList()
        );
    }


    public Task<TaskItem?> GetById(
        int id,
        CancellationToken token,
        int userId)
    {
        var task = _tasks.FirstOrDefault(
            x => x.id == id && x.UserId == userId);

        return Task.FromResult(task);
    }


    public Task Add(
        TaskItem task,
        int userId)
    {
        task.UserId = userId;
        _tasks.Add(task);

        return Task.CompletedTask;
    }


    public Task Update(
        TaskItem task,
        int userId)
    {
        var existing = _tasks.FirstOrDefault(
            x => x.id == task.id &&
                 x.UserId == userId);

        if (existing != null)
        {
            existing.title = task.title;
            existing.description = task.description;
        }

        return Task.CompletedTask;
    }


    public Task<List<TaskItem>> Search(
        string searchText,
        int userId,
        CancellationToken token,
        int dummy = 0)
    {
        var result = _tasks
            .Where(x =>
                x.UserId == userId &&
                x.title.Contains(searchText))
            .ToList();

        return Task.FromResult(result);
    }
}