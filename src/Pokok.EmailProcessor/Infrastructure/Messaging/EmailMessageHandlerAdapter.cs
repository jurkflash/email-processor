using Pokok.BuildingBlocks.Messaging.RabbitMQ;
using Pokok.EmailProcessor.Application.Services;
using Pokok.Messaging.Email;

namespace Pokok.EmailProcessor.Infrastructure.Messaging
{
    public class EmailMessageHandlerAdapter : IRabbitMQMessageHandler<EmailDispatchMessage>
    {
        private readonly EmailMessageHandler _innerHandler;

        public EmailMessageHandlerAdapter(EmailMessageHandler innerHandler)
        {
            _innerHandler = innerHandler;
        }

        public Task HandleAsync(EmailDispatchMessage message, CancellationToken cancellationToken = default)
        {
            return _innerHandler.HandleAsync(message, cancellationToken);
        }
    }
}
