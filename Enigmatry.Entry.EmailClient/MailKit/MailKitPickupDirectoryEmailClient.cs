using Enigmatry.Entry.Core.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Enigmatry.Entry.Email.MailKit;

internal class MailKitPickupDirectoryEmailClient : IEmailClient
{
    private readonly ILogger<MailKitPickupDirectoryEmailClient> _logger;
    private readonly SmtpSettings _settings;

    public MailKitPickupDirectoryEmailClient(IOptionsSnapshot<SmtpSettings> optionsSnapshot,
        ILogger<MailKitPickupDirectoryEmailClient> logger)
    {
        _settings = optionsSnapshot.Value;
        _logger = logger;
    }

    public async Task<EmailMessageSendResult> SendAsync(EmailMessage emailMessage,
        CancellationToken cancellationToken = default) =>
        (await SendBulkAsync(emailMessage.GetBulk(), cancellationToken)).First();

    public async Task<IEnumerable<EmailMessageSendResult>> SendBulkAsync(IEnumerable<EmailMessage> emailMessages,
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(_settings.PickupDirectoryLocation))
        {
            Directory.CreateDirectory(_settings.PickupDirectoryLocation);
        }

        var result = new List<EmailMessageSendResult>();

        foreach (var emailMessage in emailMessages)
        {
            var filePath = Path.Combine(_settings.PickupDirectoryLocation, $"{DateTime.Now.Ticks}.eml");

            using var message = new MimeMessage();
            message.SetEmailData(emailMessage, _settings);

            var sendResult = new EmailMessageSendResult { Message = emailMessage };
            result.Add(sendResult);

            if (!message.HasSenderAndRecipients())
            {
                _logger.LogWarning(
                    "Message with id {MessageId} is not written: it has no sender or no recipients",
                    message.MessageId);
                continue;
            }

            try
            {
                await message.WriteToAsync(filePath, cancellationToken);
                _logger.LogInformation(
                    "Message with id {MessageId} is written to {FilePath}",
                    message.MessageId, filePath);
                sendResult.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Unable to write message with id {MessageId} to {FilePath}",
                    message.MessageId, filePath);
            }
        }

        return result;
    }
}
