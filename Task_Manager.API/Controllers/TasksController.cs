using Microsoft.AspNetCore.Mvc;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Model;
using Task_Manager.Core.Services;

namespace Task_Manager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;

    public TasksController(TaskService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _service.GetAll(CancellationToken.None);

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

        var result = await _service.Add(item);

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return Ok(item);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _service.GetById(id, CancellationToken.None);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, UpdateTaskDto dto)
    {
        var task = await _service.GetById(id, CancellationToken.None);

        if (task == null)
        {
            return NotFound();
        }

        task.title = dto.title;
        task.description = dto.description;
        task.dueDate = dto.dueDate;
        task.priority = dto.priority;
        task.isCompleted = dto.isCompleted;

        var result = await _service.Update(task);

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _service.GetById(id, CancellationToken.None);

        if (task == null)
        {
            return NotFound();
        }

        var result = await _service.Delete(task);

        if (!result.Success)
        {
            return BadRequest(result.ErrorMessage);
        }

        return NoContent();
    }
}