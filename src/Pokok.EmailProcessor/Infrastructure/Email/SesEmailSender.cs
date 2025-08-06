using Amazon.Runtime.Internal;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using Microsoft.Extensions.Options;
using Pokok.EmailProcessor.Application.Interfaces;
using Pokok.EmailProcessor.Infrastructure.Configurations;
using Pokok.Messaging.Email;

namespace Pokok.EmailProcessor.Infrastructure.Email
{
    public class SesEmailSender : IEmailSender
    {
        private readonly AwsSesOptions _options;
        private readonly IAmazonSimpleEmailService _ses;

        public SesEmailSender(IOptions<AwsSesOptions> options, IAmazonSimpleEmailService ses)
        {
            _options = options.Value;
            _ses = ses;
        }

        public async Task SendAsync(EmailDispatchMessage message, CancellationToken cancellationToken = default)
        {
            var sendRequest = new SendEmailRequest
            {
                Source = _options.SenderEmail,
                Destination = new Destination { ToAddresses = message.To },
                Message = new Message
                {
                    Subject = new Content(message.Subject),
                    Body = new Body
                    {
                        Html = new Content(message.Body),
                        Text = new Content(message.Body)
                    }
                }
            };

            var response = await _ses.SendEmailAsync(sendRequest, cancellationToken);

            if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception($"Failed to send email to {message.To}. Status: {response.HttpStatusCode}");
            }
        }
    }
}
