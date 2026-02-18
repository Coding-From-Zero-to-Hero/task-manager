using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Application.Abstractions.Messaging;
using Domain.TaskItem;

namespace Application.TaskItems.Update;

public sealed record UpdateTaskItemCommand(
    Guid Id,
    string? Title,
    string? Description,
    DateTime? DueDate,
    PriorityLevels? Priority,
    Statuses? Status
) 
    : ICommand<Guid>;
