using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using Domain.TaskItem.DomainEvents;
using SharedKernel;

namespace Application.TaskItems.Create;

public class CreateTaskItemCommandHandler(
        ITaskItemRepository repository,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider
    ) : ICommandHandler<CreateTaskItemCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateTaskItemCommand command, CancellationToken cancellationToken)
    {
        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            DueDate = command.DueDate,
            Priority = command.Priority,
            Status = command.Status,
            OwnerId = userContext.UserId,
            CreatedAt = dateTimeProvider.UtcNow
        };

        taskItem.Raise(new TaskItemCreatedDomainEvent(taskItem));

        await repository.Create(taskItem, cancellationToken);

        return Result.Success(taskItem.Id);
    }
}
