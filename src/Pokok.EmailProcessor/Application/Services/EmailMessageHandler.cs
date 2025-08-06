using Pokok.EmailProcessor.Application.Interfaces;
using Pokok.Messaging.Email;

namespace Pokok.EmailProcessor.Application.Services
{
    public class EmailMessageHandler
    {
        private readonly IEmailSender _emailSender;

        public EmailMessageHandler(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task HandleAsync(EmailDispatchMessage message, CancellationToken cancellationToken = default)
        {
            await _emailSender.SendAsync(message, cancellationToken);
        }
    }
}
