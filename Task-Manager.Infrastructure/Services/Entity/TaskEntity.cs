using SQLite;
using Task_Manager.Core.Model;

public class TaskEntity
{
    [PrimaryKey]
    [AutoIncrement]
    public int id { get; set; }

    public string title { get; set; }

    public string description { get; set; }
    public DateTime dueDate { get; set; }
    public TaskItem.PriorityEnum priority { get; set; }
    public int userId { get; set; }
    public bool isCompleted { get; set; }
}