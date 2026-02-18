using Application.Abstractions.Messaging;
using Application.TaskItems.Create;
using Application.Users.Register;
using Domain.TaskItem;
using SharedKernel;
using Web.Api.Endpoints.Users;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.TaskItems;

public class Create : IEndpoint
{
    public sealed record Request(
        string Title,
        string Description,
        DateTime DueDate,
        PriorityLevels Priority,
        Statuses Status
    );

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tasks", async (
            Request request,
            ICommandHandler<CreateTaskItemCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateTaskItemCommand(
                request.Title,
                request.Description,
                request.DueDate,
                request.Priority,
                request.Status
            );

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .HasPermission(Permissions.UsersAccess)
        .WithTags(Tags.TaskItems);
    }
}
