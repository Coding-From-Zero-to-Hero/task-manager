using Application.Abstractions.Notifications;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Register;

internal sealed class UserRegisteredDomainEventHandler(
    IEmailQueue emailQueue
) : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        emailQueue.QueueEmail(
            to: domainEvent.Email,
            subject: "Welcome to our service!",
            body: $"Hello! Your account has been successfully created."
        );

        return Task.CompletedTask;
    }
}
