using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem.DomainEvents;
using SharedKernel;

namespace Application.TaskItems.Create;

internal sealed class TaskItemCreatedDomainEventHandler : IDomainEventHandler<TaskItemCreatedDomainEvent>
{
    public Task Handle(TaskItemCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
