using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using Domain.TaskItem.DomainEvents;
using SharedKernel;

namespace Application.TaskItems.Update;

internal class UpdateTaskItemCommandHandler(
        ITaskItemRepository repository,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider
    ) : ICommandHandler<UpdateTaskItemCommand, Guid>
{
    public async Task<Result<Guid>> Handle(UpdateTaskItemCommand command, CancellationToken cancellationToken)
    {
        TaskItem? taskItem = await repository.GetById(command.Id, userContext.UserId, cancellationToken);

        if (taskItem == null)
        {
            return Result.Failure<Guid>(TaskItemErrors.NotFound(command.Id));
        }

        taskItem.UpdateFields(
            command.Title,
            command.Description,
            command.DueDate,
            command.Priority,
            command.Status,
            out bool isUpdated
        );

        if (isUpdated)
        {
            taskItem.UpdatedAt = dateTimeProvider.UtcNow;

            taskItem.Raise(new TaskItemUpdatedDomainEvent(taskItem));

            await repository.Update(cancellationToken);
        }

        return Result.Success(taskItem.Id);
    }
}
