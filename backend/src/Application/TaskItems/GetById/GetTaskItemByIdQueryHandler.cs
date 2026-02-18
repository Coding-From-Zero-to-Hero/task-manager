using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using SharedKernel;

namespace Application.TaskItems.GetById;

public class GetTaskItemByIdQueryHandler(ITaskItemRepository repository, IUserContext userContext)
    : IQueryHandler<GetTaskItemByIdQuery, GetTaskItemByIdResponse>
{
    public async Task<Result<GetTaskItemByIdResponse>> Handle(GetTaskItemByIdQuery query, CancellationToken cancellationToken)
    {
        GetTaskItemByIdResponse? taskItem = await repository.GetById(query.TaskId, userContext.UserId, cancellationToken) is { } u
            ? new GetTaskItemByIdResponse
            {
                Title = u.Title,
                Description = u.Description,
                DueDate = u.DueDate,
                Priority = u.Priority,
                Status = u.Status,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt
            }
            : null;

        if (taskItem == null)
        {
            return Result.Failure<GetTaskItemByIdResponse>(TaskItemErrors.NotFound(query.TaskId));
        }

        return taskItem;
    }
}
