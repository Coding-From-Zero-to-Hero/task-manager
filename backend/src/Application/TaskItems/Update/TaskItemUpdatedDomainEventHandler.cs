using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem.DomainEvents;
using SharedKernel;

namespace Application.TaskItems.Update;

internal sealed class TaskItemUpdatedDomainEventHandler : IDomainEventHandler<TaskItemUpdatedDomainEvent>
{
    public Task Handle(TaskItemUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
