using TaskManager.Api.Enumerators;

namespace TaskManager.Api.Models;

public class AssignmentContract(int id, string title, Status status, Category category, DateOnly createDate, DateOnly dueDate)
{
    public int Id { get; set; } = id;

    public string Title { get; set; } = title;

    public Status Status { get; set; } = status;

    public Category Category { get; set; } = category;

    public DateOnly CreateDate { get; set; } = createDate;

    public DateOnly DueDate { get; set; } = dueDate;
}