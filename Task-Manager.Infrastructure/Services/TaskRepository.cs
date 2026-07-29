using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Diagnostics;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Data;
using Task_Manager.Infrastructure.Services.Entity;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.Infrastructure.Services;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }


    public async Task<List<TaskItem>> GetAll(CancellationToken token, int userId)
    {
        token.ThrowIfCancellationRequested();

        var tasks = await _db.Tasks
            .Where(t => t.UserId == userId)
            .ToListAsync(token);

        return tasks.Select(item => new TaskItem
        {
            id = item.Id,
            title = item.Title,
            description = item.Description,
            dueDate = item.DueDate,
            priority = item.Priority,
            isCompleted = item.IsCompleted
        }).ToList();
    }


    public async Task<List<TaskItem>> Search(
        string searchText,
        int priority,
        CancellationToken token,
        int userId)
    {
        token.ThrowIfCancellationRequested();

        var query = _db.Tasks
            .Where(t => t.UserId == userId);


        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(t =>
                t.Title.Contains(searchText));
        }


        if (priority > -1)
        {
            query = query.Where(t =>
                t.Priority == (PriorityEnum)priority);
        }


        var tasks = await query.ToListAsync(token);


        return tasks.Select(item => new TaskItem
        {
            id = item.Id,
            title = item.Title,
            description = item.Description,
            dueDate = item.DueDate,
            priority = item.Priority,
            isCompleted = item.IsCompleted
        }).ToList();
    }


    public async Task Add(TaskItem item, int userId)
    {
        var taskEntity = new TaskEntity
        {
            Title = item.title,
            Description = item.description,
            DueDate = DateTime.SpecifyKind(item.dueDate, DateTimeKind.Utc),
            Priority = item.priority,
            UserId = userId,
            IsCompleted = item.isCompleted
        };


        await _db.Tasks.AddAsync(taskEntity);
        await _db.SaveChangesAsync();


        item.id = taskEntity.Id;
    }


    public async Task<TaskItem?> GetById(
        int id,
        CancellationToken token,
        int userId)
    {
        token.ThrowIfCancellationRequested();


        var taskEntity = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.UserId == userId,
                token);


        if (taskEntity == null)
            return null;


        return new TaskItem
        {
            id = taskEntity.Id,
            title = taskEntity.Title,
            description = taskEntity.Description,
            dueDate = taskEntity.DueDate,
            priority = taskEntity.Priority,
            isCompleted = taskEntity.IsCompleted
        };
    }


    public async Task Update(TaskItem item, int userId)
    {
        var taskEntity = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == item.id &&
                t.UserId == userId);


        if (taskEntity == null)
            return;


        taskEntity.Title = item.title;
        taskEntity.Description = item.description;
        taskEntity.DueDate = DateTime.SpecifyKind(item.dueDate, DateTimeKind.Utc);
        taskEntity.Priority = item.priority;
        taskEntity.IsCompleted = item.isCompleted;


        _db.Tasks.Update(taskEntity);

        await _db.SaveChangesAsync();
    }


    public async Task Delete(TaskItem item)
    {
        var taskEntity = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == item.id);


        if (taskEntity == null)
            return;


        _db.Tasks.Remove(taskEntity);

        await _db.SaveChangesAsync();
    }
}