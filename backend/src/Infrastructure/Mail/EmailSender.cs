using System;
using System.Collections.Generic;
using System.Text;
using MailKit.Net.Smtp;
using Application.Abstractions.Notifications;
using MimeKit;
using MailKit.Security;
using Microsoft.Extensions.Options;

namespace Infrastructure.Mail;

public sealed class EmailSender(IOptions<EmailSettings> settings) : IEmailSender
{
    public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.Value.DisplayName, settings.Value.SenderEmail));
        message.To.Add(new MailboxAddress("Dear Client", to));
        message.Subject = subject;
        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(settings.Value.Host, settings.Value.Port, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(settings.Value.SenderEmail, settings.Value.SenderPassword, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
