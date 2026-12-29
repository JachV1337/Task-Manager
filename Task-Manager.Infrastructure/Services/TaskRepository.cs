using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Diagnostics;
using Task_Manager.Core.Common;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Data;
using Task_Manager.Infrastructure.Entity;
using static Task_Manager.Core.Model.TaskItem;

namespace Task_Manager.Infrastructure.Services;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }


    public async Task<List<TaskItem>> GetAll(int userId,CancellationToken token)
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


    public async Task<Result> Add(TaskItem item, int userId)
    {
        var taskEntity = ConvertToEntity(item,userId);


        await _db.Tasks.AddAsync(taskEntity);
        await _db.SaveChangesAsync();


        item.id = taskEntity.Id;

        return Result.Ok();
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


        return ConvertToItem(taskEntity);
    }


    public async Task<Result> Update(TaskItem item, int userId)
    {
        var taskEntity = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == item.id &&
                t.UserId == userId);


        if (taskEntity == null)
            return Result.Fail("Can't be null");


        taskEntity.Title = item.title;
        taskEntity.Description = item.description;
        taskEntity.DueDate = DateTime.SpecifyKind(item.dueDate, DateTimeKind.Utc);
        taskEntity.Priority = item.priority;
        taskEntity.IsCompleted = item.isCompleted;


        _db.Tasks.Update(taskEntity);

        await _db.SaveChangesAsync();

        return Result.Ok();
    }


    public async Task<Result> Delete(TaskItem? item)
    {
        if (item is null)
            return Result.Fail("Can't be null");
        var taskEntity = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == item.id);


        if (taskEntity is null)
            return Result.Fail("Can't be null");


        _db.Tasks.Remove(taskEntity);

        await _db.SaveChangesAsync();

        return Result.Ok();
    }

    public TaskItem ConvertToItem(TaskEntity taskEntity)
    {
        var item  = new TaskItem 
        { 
            id = taskEntity.Id,
            title = taskEntity.Title,
            dueDate = taskEntity.DueDate = DateTime.SpecifyKind(taskEntity.DueDate, DateTimeKind.Local),
            priority = taskEntity.Priority,
            isCompleted = taskEntity.IsCompleted,
            UserId = taskEntity.UserId
        };

        return item;
    }
    public TaskEntity ConvertToEntity(TaskItem taskItem,int userId)
    {
        var entity = new TaskEntity
        {
            Id = taskItem.id,
            Title = taskItem.title,
            Description = taskItem.description,
            DueDate = taskItem.dueDate = DateTime.SpecifyKind(taskItem.dueDate, DateTimeKind.Utc),
            Priority = taskItem.priority,
            IsCompleted = taskItem.isCompleted,
            UserId = userId
        };
        return entity;
    }
}