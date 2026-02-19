using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using SharedKernel;

namespace Application.TaskItems.GetAll;

public sealed class GetAllTaskItemsQueryHandler(
    ITaskItemRepository repository,
    IUserContext userContext
) : IQueryHandler<GetAllTaskItemsQuery, GetAllTaskItemsQueryResponse>
{
    public async Task<Result<GetAllTaskItemsQueryResponse>> Handle(GetAllTaskItemsQuery query, CancellationToken cancellationToken)
    {
        List<TaskItem> taskItems = await repository.GetAll(userContext.UserId, cancellationToken);

        GetAllTaskItemsQueryResponse response = new();
        foreach (TaskItem taskItem in taskItems)
        {
            response.TaskItems.Add(new TaskListItem
            {
                Id = taskItem.Id,
                Title = taskItem.Title,
                DueDate = taskItem.DueDate,
                Priority = taskItem.Priority,
                Status = taskItem.Status
            });
        }

        return Result.Success(response);
    }
}
