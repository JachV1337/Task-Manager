using Task_Manager.Core.Model;
using System.ComponentModel.DataAnnotations;

namespace Task_Manager.Core.DTO;

public class UpdateTaskDto
{
    public int id { get; set; }
    [Required]
    [MinLength(3, ErrorMessage = "Title must be at least 3 characters long.")]
    [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string title { get; set; }

    [MaxLength(500)]
    public string description { get; set; }

    public DateTime dueDate { get; set; }

    public TaskItem.PriorityEnum priority { get; set; }

    public bool isCompleted { get; set; }
}