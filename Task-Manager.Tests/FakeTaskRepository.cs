using Task_Manager.Core.Common;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;

namespace Task_Manager.Tests;

public class FakeTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();
    public List<TaskItem> Tasks => _tasks;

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


    public Task<Result> Add(
        TaskItem task,
        int userId)
    {
        task.UserId = userId;
        _tasks.Add(task);

        return Task.FromResult(Result.Ok());
    }

    public Task<Result> Delete(TaskItem? item)
    {
        if(item is null)
        {
            return Task.FromResult(
            Result.Fail("Can't be null")
            );
        }
        var taskToRemove = _tasks.FirstOrDefault(t => t.id == item.id);

        if (taskToRemove is null)
        {
            return Task.FromResult(
            Result.Fail("Can't be null")
            );
        }

        _tasks.Remove(taskToRemove);
        return Task.FromResult(
            Result.Ok()
            );
    }

    public Task<List<TaskItem>> GetAll(int userId, CancellationToken ct)
    {
        var tasks = _tasks.FindAll(t => t.UserId == userId);
        return Task.FromResult(
            tasks
            );
    }


    public Task<Result> Update(
        TaskItem task,
        int userId)
    {
        if (task is null)
            return Task.FromResult(Result.Fail("Can't be null"));
        var existing = _tasks.FirstOrDefault(
            x => x.id == task.id &&
                 x.UserId == userId);

        if (existing != null)
        {
            existing.title = task.title;
            existing.description = task.description;
        }

        return Task.FromResult(Result.Ok());
    }


    public Task<List<TaskItem>> Search(string searchText, int priorityInt, CancellationToken token, int userId)
    {
        var result = _tasks
            .Where(x =>
                x.UserId == userId &&
                x.title.Contains(searchText))
            .ToList();

        return Task.FromResult(result);
    }
}