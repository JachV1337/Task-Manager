using SQLite;
using Task_Manager.Core.Model;

public class TaskEntity
{
    [PrimaryKey]
    [AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }
}