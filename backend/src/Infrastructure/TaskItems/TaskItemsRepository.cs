using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Data;
using Application.Abstractions.Repositories;
using Domain.TaskItem;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.TaskItems;

internal class TaskItemsRepository(IApplicationDbContext context) : ITaskItemRepository
{
    public async Task Create(TaskItem taskItem, CancellationToken cancellationToken)
    {
        await context.TaskItems.AddAsync(taskItem, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task Delete(TaskItem taskItem, CancellationToken cancellationToken)
    {
        context.TaskItems.Remove(taskItem);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<TaskItem>> GetAll(Guid userId, CancellationToken cancellationToken)
    {
        return await context.TaskItems
            .Where(t => t.OwnerId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> GetById(Guid TaskId, Guid userId, CancellationToken cancellationToken)
    {
        return await context.TaskItems
            .FirstOrDefaultAsync(
                t => t.Id == TaskId && t.OwnerId == userId,
                cancellationToken
            );
    }

    public Task Update(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
