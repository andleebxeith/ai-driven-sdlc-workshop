using TaskApi;
using Xunit;

public class TaskPriorityTests
{
    // Criterion 1: Priority supports Low, Medium and High
    [Theory]
    [InlineData("Low", TaskPriority.Low)]
    [InlineData("Medium", TaskPriority.Medium)]
    [InlineData("High", TaskPriority.High)]
    [InlineData("high", TaskPriority.High)]
    [InlineData(" Low ", TaskPriority.Low)]
    public void TryParse_ValidNames_ReturnsPriority(string input, TaskPriority expected)
    {
        Assert.True(PriorityParser.TryParse(input, out var result));
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(TaskPriority.Low)]
    [InlineData(TaskPriority.Medium)]
    [InlineData(TaskPriority.High)]
    public void Add_StoresRequestedPriority(TaskPriority priority)
    {
        var store = new TaskStore();
        var task = store.Add("Task", priority);
        Assert.Equal(priority, task.Priority);
    }

    // Criterion 2: Default priority is Medium
    [Fact]
    public void Add_WithoutPriority_DefaultsToMedium()
    {
        var store = new TaskStore();
        Assert.Equal(TaskPriority.Medium, store.Add("Task").Priority);
    }

    [Fact]
    public void TryParse_Null_DefaultsToMedium()
    {
        Assert.True(PriorityParser.TryParse(null, out var result));
        Assert.Equal(TaskPriority.Medium, result);
    }

    // Criterion 3: Invalid priorities are rejected
    [Theory]
    [InlineData("Urgent")]
    [InlineData("Critical")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1")]
    [InlineData("5")]
    public void TryParse_InvalidValues_ReturnsFalse(string input)
    {
        Assert.False(PriorityParser.TryParse(input, out _));
    }

    // Criterion 4: Existing tasks remain compatible
    [Fact]
    public void ExistingTask_WithoutPriority_ReadsAsMedium()
    {
        var legacy = new TaskItem { Title = "Created before priority existed" };
        Assert.Equal(TaskPriority.Medium, legacy.Priority);
    }

    [Fact]
    public void Complete_PreservesPriority()
    {
        var store = new TaskStore();
        var task = store.Add("Task", TaskPriority.High);

        var completed = store.Complete(task.Id);

        Assert.Equal(TaskPriority.High, completed!.Priority);
        Assert.True(completed.IsCompleted);
    }
}
