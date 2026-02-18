using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem;
using Microsoft.VisualBasic;

namespace Application.TaskItems.GetById;

public sealed record GetTaskItemByIdResponse
{
    public string Title { get; init; }
    public string Description { get; init; }
    public DateTime DueDate { get; set; }
    public PriorityLevels Priority { get; set; }
    public Statuses Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
