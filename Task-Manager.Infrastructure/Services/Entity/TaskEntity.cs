using Task_Manager.Core.Model;

namespace Task_Manager.Infrastructure.Services.Entity;

public class TaskEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    public DateTime DueDate { get; set; }

    public TaskItem.PriorityEnum Priority { get; set; }

    public int UserId { get; set; }

    public bool IsCompleted { get; set; }

    public UserEntity User { get; set; } = null!;
}