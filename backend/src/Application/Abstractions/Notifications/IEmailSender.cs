using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Notifications;

public interface IEmailSender
{
    Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken);
}
