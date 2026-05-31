using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using Movies.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Implementation
{
    public class MailKitEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public MailKitEmailSender(IConfiguration config) => _config = config;

        public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
        {
            var host = _config["Email:Smtp:Host"];
            var portStr = _config["Email:Smtp:Port"];
            var user = _config["Email:Smtp:User"];
            var pass = _config["Email:Smtp:Pass"];
            var from = _config["Email:Smtp:From"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(portStr) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(from))
            {
                throw new InvalidOperationException("SMTP settings are missing. Check Email:Smtp configuration.");
            }

            if (!int.TryParse(portStr, out var port))
                throw new InvalidOperationException("Email:Smtp:Port must be a valid integer.");

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(from));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            // Auto picks the correct mode (SSL 465, StartTLS 587, etc.)
            await client.ConnectAsync(host, port, SecureSocketOptions.Auto, ct);

            // Optional but nice:
            client.AuthenticationMechanisms.Remove("XOAUTH2");

            await client.AuthenticateAsync(user, pass, ct);
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);
        }
    }

}
