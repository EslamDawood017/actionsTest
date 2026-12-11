using TaskApi.Services;

namespace TaskApi.Tests;

public class TaskServiceTests
{
    [Fact]
    public void Add_ValidTitle_ReturnsCreatedTask()
    {
        var service = new TaskService();

        var task = service.Add("  Learn GitHub Actions  ");

        Assert.Equal(1, task.Id);
        Assert.Equal("Learn GitHub Actions", task.Title);
        Assert.False(task.IsCompleted);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_EmptyTitle_ThrowsArgumentException(string title)
    {
        var service = new TaskService();

        Assert.Throws<ArgumentException>(() => service.Add(title));
    }

    [Fact]
    public void Complete_ExistingTask_MarksTaskCompleted()
    {
        var service = new TaskService();
        var task = service.Add("Write xUnit tests");

        var result = service.Complete(task.Id);

        Assert.True(result);
        Assert.Single(service.GetAll());
        Assert.True(service.GetAll()[0].IsCompleted);
    }
}
