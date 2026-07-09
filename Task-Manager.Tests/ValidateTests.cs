using Task_Manager.Core.Common;
using Task_Manager.Core.Model;

namespace Task_Manager.Tests;

public class ValidateTests
{
    [Fact]
    public void Validate_Should_Return_Success_When_Task_Is_Valid()
    {
        // Arrange
        var task = new TaskItem
        {
            title = "Test task",
            description = "Opis",
            priority = TaskItem.PriorityEnum.High,
            dueDate = DateTime.Now
        };


        // Act
        var result = Validator.Validate(task);


        // Assert
        Assert.True(result.Success);
    }
    [Fact]
    public void Validate_Should_Fail_When_Title_Is_Empty()
    {
        // Arrange
        var task = new TaskItem
        {
            title = "",
            description = "Opis"
        };


        // Act
        var result = Validator.Validate(task);


        // Assert
        Assert.False(result.Success);

        Assert.NotNull(result.ErrorMessage);
    }
    [Fact]
    public void Validate_Should_Fail_When_Title_Is_Too_Short()
    {
        var task = new TaskItem
        {
            title = "ab"
        };


        var result = Validator.Validate(task);


        Assert.False(result.Success);
    }
}