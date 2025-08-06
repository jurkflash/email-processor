using Pokok.Messaging.Email;

namespace Pokok.EmailProcessor.Application.Interfaces
{
    public interface IEmailSender
    {
        Task SendAsync(EmailDispatchMessage message, CancellationToken cancellationToken = default);
    }
}
