using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem;

namespace Application.Abstractions.Repositories;

public interface ITaskItemRepository
{
    Task<TaskItem> GetById(Guid TaskId, Guid userId, CancellationToken cancellationToken);
    Task<List<TaskItem>> GetAll(Guid userId, CancellationToken cancellationToken);
    Task Create(TaskItem taskItem, CancellationToken cancellationToken);
    Task Update(CancellationToken cancellationToken);
    Task Delete(TaskItem taskItem, CancellationToken cancellationToken);
}
