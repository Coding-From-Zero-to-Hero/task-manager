using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Notifications;

public interface IEmailQueue
{
    void QueueEmail(string to, string subject, string body);
    Task<EmailRequest?> DequeueAsync(CancellationToken cancellationToken);
}

public record EmailRequest(string To, string Subject, string Body);
