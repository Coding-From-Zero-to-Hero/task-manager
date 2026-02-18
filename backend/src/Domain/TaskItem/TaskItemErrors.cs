using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.TaskItem;

public static class TaskItemErrors
{
    public static Error NotFound(Guid taskItemId) => Error.NotFound(
        "TaskItems.NotFound",
        $"The task item with the Id = '{taskItemId}' was not found");

    public static Error InvalidStatus(Statuses currentStatus, Statuses newStatus) => Error.Failure(
        "TaskItems.InvalidStatus",
        $"Cannot set status '{newStatus}'. Valid statuses are: ToDo (1), InProgress (2), Completed (3).");

    public static Error InvalidPriorityLevel(int priorityLevel) => Error.Failure(
    "TaskItems.InvalidPriorityLevel",
    $"The priority level '{priorityLevel}' is not valid. Valid levels are: Low (1), Medium (2), High (3).");

    public static Error InvalidDueDate(DateTime dueDate) => Error.Failure(
        "TaskItems.InvalidDueDate",
        $"The due date '{dueDate}' cannot be in the past.");
}
