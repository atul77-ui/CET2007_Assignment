namespace CET2007_Assignment.Models;

public sealed class TaskItem : WorkItem
{
    public TaskItem(
        string id, string title, string? description, DateTime createdAt,
        DateOnly dueDate, Priority priority, TaskState status,
        string assignee, string projectId) 
        : base(id, title, description, createdAt)
    {
        DueDate = RequiredDate(dueDate);
        Priority = Guard.Defined(priority, "priority");
        Status = Guard.Defined(status, "status");
        Assignee = Guard.Required(assignee, "Assignee");
        ProjectId = Guard.Required(projectId, "Project");
    }

    public DateOnly DueDate { get; private set; }
    public Priority Priority { get; private set; }
    public TaskState Status { get; private set; }
    public string Assignee { get; private set; }
    public string ProjectId { get; private set; }

    public bool IsOverdue(DateOnly today) =>
        Status != TaskState.Done && DueDate < today;

    public bool IsUpcoming(DateOnly today, int days) =>
        Status != TaskState.Done && DueDate >= today && DueDate <= today.AddDays(days);

    public void UpdateStatus(TaskState newStatus) =>
        Status = Guard.Defined(newStatus, "Status");

    public void UpdateDetails(
        string title, string? description, DateOnly dueDate, Priority priority, string assignee)
    { 
        DateOnly ValidDuedate = RequiredDate(dueDate);
        Priority validPriority = Guard.Defined(priority, "Priority");
        string validAssignee = Guard.Required(assignee, "Assignee");
        ChangeText(title, description);

        DueDate = ValidDuedate;
        Priority = validPriority;
        Assignee = validAssignee;
    }

    public void MoveToProject(string projectId) =>
        ProjectId = Guard.Required(projectId, "Project");

    public override string GetSummary() =>
        $"{Title} | {Status.ToDisplayText()} | {Priority} | due {IsoDate.ToText(DueDate)} | {Assignee}";

    private static DateOnly RequiredDate(DateOnly date) =>
        date == default ? throw new ArgumentException("Due date is required.") : date;
}