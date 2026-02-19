using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem;

namespace Application.TaskItems.GetAll;

public sealed record GetAllTaskItemsQueryResponse
{
    public List<TaskListItem> TaskItems { get; init; } = [];
}

public sealed record TaskListItem
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public PriorityLevels Priority { get; set; }
    public Statuses Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
