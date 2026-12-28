using CET2007_Assignment.Models;
using System.Reflection;

namespace CET2007_Assignment.models;

public abstract class WorkItem
{
    protected WorkItem(string id, string title, string? description, DateTime createdAt)
    {
        if (createdAt == default)
            throw new ArgumentException("Creation time is required");

        id = Guard.Required(id, "ID");
        Title = Guard.Required(title, "Title");
        description = (description ?? string.Empty).Trim();
        CreatedAt = createdAt;
    }

    public string Id{get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get;}

    // Each kind of work item must write its own version.
    public abstract string GetSummary();

    protected void ChangeText(string title, string? description)
    {
        Title = Guard.Required(title, "Title");
        Description = (description ?? string.Empty).Trim();
    }
}