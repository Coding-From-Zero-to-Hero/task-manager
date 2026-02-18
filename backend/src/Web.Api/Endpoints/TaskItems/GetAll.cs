using Application.Abstractions.Messaging;
using Application.TaskItems.GetAll;
using SharedKernel;
using Web.Api.Endpoints.Users;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.TaskItems;

public class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tasks", async (
            IQueryHandler<GetAllTaskItemsQuery, GetAllTaskItemsQueryResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetAllTaskItemsQuery();

            Result<GetAllTaskItemsQueryResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .HasPermission(Permissions.UsersAccess)
        .WithTags(Tags.TaskItems);
    }
}
