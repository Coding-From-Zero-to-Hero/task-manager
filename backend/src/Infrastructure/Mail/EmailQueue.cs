using System.Threading.Channels;
using Application.Abstractions.Notifications;

namespace Web.Api.Infrastructure;

public class EmailQueue : IEmailQueue
{
    private readonly Channel<EmailRequest> _channel = Channel.CreateUnbounded<EmailRequest>();

    public async Task<EmailRequest?> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _channel.Reader.ReadAsync(cancellationToken);
    }

    public void QueueEmail(string to, string subject, string body)
    {
        _channel.Writer.TryWrite(new EmailRequest(to, subject, body));
    }
}
