using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using SharedKernel;

namespace Application.TaskItems.Delete;

public class DeleteTaskItemCommandHandler(
    ITaskItemRepository repository,
    IUserContext userContex
) : ICommandHandler<DeleteTaskItemCommand, Guid>
{
    public async Task<Result<Guid>> Handle(DeleteTaskItemCommand request, CancellationToken cancellationToken)
    {
        TaskItem? taskItem = await repository.GetById(request.TaskId, userContex.UserId, cancellationToken);

        if (taskItem == null)
        {
            return Result.Failure<Guid>(TaskItemErrors.NotFound(request.TaskId));
        }

        await repository.Delete(taskItem, cancellationToken);

        return Result.Success(request.TaskId);
    }
}
