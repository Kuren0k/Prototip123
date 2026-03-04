using System;

namespace Prototip123.Models;

public enum WorkStatus { Todo, InProgress, Done }
public enum WorkPriority { Low, Medium, High }

public class WorkItem
{
    public int Id { get; set; }
    public string Caption { get; set; } = "";
    public string BoardTitle { get; set; } = "";
    public WorkStatus Status { get; set; }
    public WorkPriority Priority { get; set; }
    public DateTime DueDate { get; set; }
}