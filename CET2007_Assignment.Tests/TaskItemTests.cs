using CET2007_Assignment.Models;

namespace CET2007_Assignment.Tests;

public class TaskItemTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankTitle_IsRejected(string title)
    {
        Assert.Throws<ArgumentException>(() => TestData.CreateTask(title: title));
    }

    [Theory]
    [InlineData(-1, true, false)]
    [InlineData(0, false, true)]
    [InlineData(7, false, true)]
    [InlineData(8, false, false)]
    public void ReportDates_AreCorrect(int daysFromToday, bool overdue, bool upcoming)
    {
        TaskItem task = TestData.CreateTask(dueDate: TestData.Today.AddDays(daysFromToday));

        Assert.Equal(overdue, task.IsOverdue(TestData.Today));
        Assert.Equal(upcoming, task.IsUpcoming(TestData.Today, 7));
    }

    [Fact]
    public void DoneTask_IsNeverOverdue()
    {
        TaskItem task = TestData.CreateTask(
            status: TaskState.Done, dueDate: TestData.Today.AddDays(-1));

        Assert.False(task.IsOverdue(TestData.Today));
    }

    [Fact]
    public void WrongUpdate_LeavesTaskUnchanged()
    {
        TaskItem task = TestData.CreateTask();

        Assert.Throws<ArgumentException>(() =>
            task.UpdateDetails("", "", TestData.Today, Priority.Critical, "Bikash"));

        Assert.Equal("Test task", task.Title);
        Assert.Equal(Priority.Medium, task.Priority);
    }
}