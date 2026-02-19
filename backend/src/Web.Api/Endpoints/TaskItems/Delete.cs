using Application.Abstractions.Messaging;
using Application.TaskItems.Delete;
using SharedKernel;
using Web.Api.Endpoints.Users;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.TaskItems;

public class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("tasks/{taskId}", async (
            Guid taskId,
            ICommandHandler<DeleteTaskItemCommand, Guid> handler,
            CancellationToken cancellationToken) =>        
        {
            var command = new DeleteTaskItemCommand(taskId);

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .HasPermission(Permissions.UsersAccess)
        .WithTags(Tags.TaskItems);
    }
}
