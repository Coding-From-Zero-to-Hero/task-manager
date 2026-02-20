using Application.Abstractions.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Web.Api.Infrastructure;

public class EmailBackgroundWorker(
    IEmailQueue queue,
    IServiceProvider serviceProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            EmailRequest? email = await queue.DequeueAsync(stoppingToken);
            if (email != null)
            {
                using IServiceScope scope = serviceProvider.CreateScope();
                IEmailSender emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                await emailSender.SendEmailAsync(email.To, email.Subject, email.Body, stoppingToken);
            }
        }
    }
}
