using Task_Manager.Core.Model;

namespace Task_Manager.Core.DTO;

public class UpdateTaskDto
{
    public string title { get; set; }

    public string description { get; set; }

    public DateTime dueDate { get; set; }

    public TaskItem.PriorityEnum priority { get; set; }

    public bool isCompleted { get; set; }
}