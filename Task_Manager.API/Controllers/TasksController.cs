using Microsoft.AspNetCore.Mvc;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Model;
using Task_Manager.Core.Services;
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;

namespace Task_Manager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;

    public TasksController(TaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(string? search, string? priority)
    {
        Debug.WriteLine("TaskControler.GetAll()");
        var userId = GetUserId();
        Debug.WriteLine($"[GetAll] Fetching tasks for UserId={userId}");
        List<TaskItem> tasks = new();
        if (search is not null || !string.IsNullOrWhiteSpace(priority))
        {
            tasks = await _service.Search(search, priority, CancellationToken.None, userId);
        }
        else
        {
            tasks = await _service.GetAll(CancellationToken.None, userId);
        }
        

        Debug.WriteLine($"[GetAll] Found {tasks.Count} tasks for UserId={userId}");

        return Ok(tasks);
    }


    [HttpPost]
    public async Task<IActionResult> Add(CreateTaskDto dto)
    {
        var item = new TaskItem
        {
            title = dto.title,
            description = dto.description,
            dueDate = dto.dueDate,
            priority = dto.priority,
            isCompleted = false
        };

        var result = await _service.Add(item,GetUserId());

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return Ok(item);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _service.GetById(id, CancellationToken.None, GetUserId());

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, UpdateTaskDto dto)
    {
        var task = await _service.GetById(id, CancellationToken.None, GetUserId());

        if (task == null)
        {
            return NotFound();
        }

        Debug.WriteLine($"UPDATE TaskId={id}, UserId={GetUserId()}");

        // ✅ Apply DTO fields to task object before updating
        task.title = dto.title;
        task.description = dto.description;
        task.dueDate = dto.dueDate;
        task.priority = dto.priority;
        task.isCompleted = dto.isCompleted;

        var result = await _service.Update(task, GetUserId());

        Debug.WriteLine($"RESULT={result.Success}");

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _service.GetById(id, CancellationToken.None, GetUserId());

        if (task == null)
        {
            return NotFound();
        }

        var result = await _service.Delete(task, GetUserId());

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return NoContent();
    }
    private int GetUserId()
    {
        var userIdClaim = User.FindFirst("UserId");
        if (userIdClaim == null)
        {
            Debug.WriteLine("[GetUserId] ERROR: UserId claim not found in token!");
            throw new InvalidOperationException("UserId claim not found in token");
        }

        var userId = int.Parse(userIdClaim.Value);
        Debug.WriteLine($"[GetUserId] Extracted UserId={userId}");
        return userId;
    }
}