using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Messaging;
using Domain.TaskItem;

namespace Application.TaskItems.Create;

public sealed record CreateTaskItemCommand
(
    string Title,
    string Description,
    DateTime DueDate,
    PriorityLevels Priority,
    Statuses Status
)
    : ICommand<Guid>;
