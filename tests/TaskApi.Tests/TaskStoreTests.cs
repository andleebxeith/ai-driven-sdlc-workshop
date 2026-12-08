using TaskApi;
using Xunit;

public class TaskStoreTests
{
    [Fact]
    public void Add_StoresTask()
    {
        var store = new TaskStore();
        var task = store.Add("Write docs");

        Assert.Single(store.List());
        Assert.Equal("Write docs", task.Title);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void Complete_MarksTaskCompleted()
    {
        var store = new TaskStore();
        var task = store.Add("Ship it");

        var result = store.Complete(task.Id);

        Assert.NotNull(result);
        Assert.True(result!.IsCompleted);
    }

    [Fact]
    public void Complete_UnknownId_ReturnsNull()
    {
        var store = new TaskStore();
        Assert.Null(store.Complete(Guid.NewGuid()));
    }
}
