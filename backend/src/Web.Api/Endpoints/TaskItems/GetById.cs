using Application.Abstractions.Messaging;
using Application.TaskItems.GetById;
using SharedKernel;
using Web.Api.Endpoints.Users;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.TaskItems;

public class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tasks/{taskId}", async (
            Guid taskId,
            IQueryHandler<GetTaskItemByIdQuery, GetTaskItemByIdResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetTaskItemByIdQuery(taskId);

            Result<GetTaskItemByIdResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .HasPermission(Permissions.UsersAccess)
        .WithTags(Tags.TaskItems);
    }
}
