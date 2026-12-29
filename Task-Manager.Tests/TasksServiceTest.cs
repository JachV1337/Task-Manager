using Task_Manager.Core.Model;
using Task_Manager.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Task_Manager.Core.Interface;

namespace Task_Manager.Tests;

public class TaskServiceTests
{
    const int userId = 0;
    [Fact]
    public async Task AddTask_Should_Add_Task_When_Data_Is_Valid()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;
        var service = new TaskService(repo, logger);

        var task = new TaskItem
        {
            title = "Test task",
            description = "Opis",
            priority = TaskItem.PriorityEnum.High,
            dueDate = DateTime.Now
        };


        // Act
        var result = await service.Add(task,userId);


        // Assert
        Assert.True(result.Success);
        Assert.Single(repo.Tasks);
        Assert.Equal("Test task", repo.Tasks[0].title);
    }
    [Fact]
    public async Task Add_Should_Add_Task_When_Task_Is_Valid()
    {
        // Arrange
        var repo = new FakeTaskRepository();

        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);

        var task = new TaskItem
        {
            title = "Test task",
            description = "Opis testowy",
            dueDate = DateTime.Now,
            priority = TaskItem.PriorityEnum.High
        };


        // Act
        var result = await service.Add(task,userId);


        // Assert
        Assert.True(result.Success);

        Assert.Single(repo.Tasks);

        Assert.Equal(
            "Test task",
            repo.Tasks[0].title);
    }
    [Fact]
    public async Task Add_Should_Fail_When_Title_Is_Empty()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);

        var task = new TaskItem
        {
            title = "",
            description = "Test",
            priority = TaskItem.PriorityEnum.Low,
            dueDate = DateTime.Now
        };


        // Act
        var result = await service.Add(task,userId);


        // Assert
        Assert.False(result.Success);

        Assert.Empty(repo.Tasks);

        Assert.NotNull(result.ErrorMessage);
    }
    [Fact]
    public async Task Update_Should_Update_Task_When_Valid()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);

        var task = new TaskItem
        {
            id = 1,
            title = "Old Title",
            description = "Old Description",
            priority = TaskItem.PriorityEnum.Low,
            dueDate = DateTime.Now
        };

        await repo.Add(task,userId);


        // zmiana danych
        task.title = "Updated Task";
        task.description = "Updated Description";
        task.priority = TaskItem.PriorityEnum.High;


        // Act
        var result = await service.Update(task,userId);


        // Assert
        Assert.True(result.Success);

        Assert.Single(repo.Tasks);

        Assert.Equal(
            "Updated Task",
            repo.Tasks[0].title);

        Assert.Equal(
            TaskItem.PriorityEnum.High,
            repo.Tasks[0].priority);
    }
    [Fact]
    public async Task Delete_Should_Delete_Task_When_Exists()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);

        var task = new TaskItem
        {
            id = 1,
            title = "Test task",
            description = "Test description",
            priority = TaskItem.PriorityEnum.Low,
            dueDate = DateTime.Now
        };

        await service.Add(task,userId);


        // Act
        var result = await service.Delete(task,userId);


        // Assert
        Assert.True(result.Success);
        Console.WriteLine(repo.Tasks.Count);
        Assert.Empty(repo.Tasks);
    }
    [Fact]
    public async Task Delete_Should_Fail_When_Task_Is_Null()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);


        // Act
        var result = await service.Delete(null,userId);


        // Assert
        Assert.False(result.Success);
        Assert.Equal(
            "Item not found.",
            result.ErrorMessage);
    }
    [Fact]
    public async Task Search_Should_Return_Matching_Tasks()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);


        await service.Add(new TaskItem
        {
            id = 1,
            title = "Buy milk",
            priority = TaskItem.PriorityEnum.High
        },
        userId);

        await service.Add(new TaskItem
        {
            id = 2,
            title = "Clean room",
            priority = TaskItem.PriorityEnum.Low
        },
        userId);


        // Act
        var result = await service.Search(
            "Buy",
            "High",
            CancellationToken.None,
            userId);


        // Assert
        Assert.Single(result);

        Assert.Equal(
            "Buy milk",
            result[0].title);
    }
    [Fact]
    public async Task GetAll_Should_Return_All_Tasks()
    {
        // Arrange
        var repo = new FakeTaskRepository();
        var logger = NullLogger<TaskService>.Instance;

        var service = new TaskService(repo, logger);


        await repo.Add(new TaskItem
        {
            id = 1,
            title = "Task 1",
            priority = TaskItem.PriorityEnum.Low
        },
        userId);

        await repo.Add(new TaskItem
        {
            id = 2,
            title = "Task 2",
            priority = TaskItem.PriorityEnum.High
        },
        userId);


        // Act
        var result = await service.GetAll(CancellationToken.None,userId);


        // Assert
        Assert.NotNull(result);

        Assert.Equal(2, result.Count);

        Assert.Contains(
            result,
            x => x.title == "Task 1");

        Assert.Contains(
            result,
            x => x.title == "Task 2");
    }
}