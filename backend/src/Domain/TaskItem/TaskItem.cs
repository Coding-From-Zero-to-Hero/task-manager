using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.TaskItem;

public class TaskItem: Entity
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public PriorityLevels Priority { get; set; } = PriorityLevels.Low;
    public Guid OwnerId { get; set; }
    public Statuses Status { get; set; } = Statuses.ToDo;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }


    public void UpdateFields(
        string? title,
        string? description,
        DateTime? dueDate,
        PriorityLevels? priority,
        Statuses? status,
        out bool isUpdated
    )
    {
        isUpdated = false;

        if (title != null
            && !string.Equals(title, Title, StringComparison.Ordinal))
        {
            Title = title;
            isUpdated = true;
        }

        if (description != null
            && !string.Equals(description, Description, StringComparison.Ordinal))
        {
            Description = description;
            isUpdated = true;
        }

        if (dueDate.HasValue
            && dueDate.Value != DueDate)
        {
            DueDate = dueDate.Value;
            isUpdated = true;
        }

        if (priority.HasValue
            && priority.Value != Priority)
        {
            Priority = priority.Value;
            isUpdated = true;
        }

        if (status.HasValue
            && status.Value != Status)
        {
            Status = status.Value;
            isUpdated = true;
        }
    }
}
