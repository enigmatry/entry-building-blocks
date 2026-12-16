using System.Text;
using Enigmatry.Entry.Core.Settings;
using Enigmatry.Entry.Email.MailKit;
using Enigmatry.Entry.Email.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.Email.Tests;

[Category("unit")]
public class MailKitPickupDirectoryEmailClientFixture
{
    private IEmailClient _client;
    private string _emptyPickupDirectory;

    [SetUp]
    public void Setup()
    {
        _client = CreateClient();
        _emptyPickupDirectory = Path.Combine(
            TestContext.CurrentContext.TestDirectory, "pickup", TestContext.CurrentContext.Test.ID);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_emptyPickupDirectory))
        {
            Directory.Delete(_emptyPickupDirectory, true);
        }
    }

    [Test]
    public void ClientShouldGetResolved() => _client.ShouldBeOfType(typeof(MailKitPickupDirectoryEmailClient));

    [TestCase(nameof(SmtpSettings.CatchAllAddress), "postmaster")]
    [TestCase(nameof(SmtpSettings.CatchAllAddress), "not an address")]
    [TestCase(nameof(SmtpSettings.From), "noreply")]
    public async Task MessageWithoutSenderOrRecipientsIsNotWritten(string settingName, string settingValue)
    {
        var client = CreateClient(
            new(nameof(SmtpSettings.PickupDirectoryLocation), _emptyPickupDirectory),
            new(settingName, settingValue));

        var result = await client.SendAsync(new EmailMessage("receiver@enigmatry.com", "Test message", "body"));

        result.Success.ShouldBeFalse();
        Directory.EnumerateFiles(_emptyPickupDirectory).ShouldBeEmpty();
    }

    [Test]
    public async Task CatchAllAddressReplacesTheRecipients()
    {
        var client = CreateClient(
            new(nameof(SmtpSettings.PickupDirectoryLocation), _emptyPickupDirectory),
            new(nameof(SmtpSettings.From), "sender@enigmatry.com"),
            new(nameof(SmtpSettings.CatchAllAddress), "catchall@enigmatry.com"));

        var result = await client.SendAsync(new EmailMessage("receiver@enigmatry.com", "Test message", "body"));

        result.Success.ShouldBeTrue();
        using var written = await MimeMessage.LoadAsync(Directory.EnumerateFiles(_emptyPickupDirectory).Single());
        written.GetRecipients().Select(recipient => recipient.Address).ShouldBe(["catchall@enigmatry.com"]);
    }

    private static IEmailClient CreateClient(params KeyValuePair<string, string?>[] smtpSettings)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddEntryEmailClient(TestConfigurationBuilder.Build(smtpSettings));
        return services.BuildServiceProvider().GetRequiredService<IEmailClient>();
    }

    [Test]
    public async Task TestSendMessage()
    {
        var messageBody = "This is a test message";
        var sender = "sender@enigmatry.com";
        var receiver = "receiver@enigmatry.com";
        var attachment1FileName = "test1.txt";
        var attachment1Contents = "This is a test";
        var attachment2FileName = "test2.txt";
        var attachment2Contents = "This is another test";

        var message = new EmailMessage(
            new List<string> { receiver },
            "Test message",
            messageBody)
        {
            From = new EmailMessageAddress(sender)
        };
        message.Attachments.Add(attachment1FileName, Encoding.ASCII.GetBytes(attachment1Contents));
        message.Attachments.Add(attachment2FileName, Encoding.ASCII.GetBytes(attachment2Contents));
        await _client.SendAsync(message);

        var pathToFile = new DirectoryInfo(TestContext.CurrentContext.TestDirectory).EnumerateFiles("*.eml")
            .OrderByDescending(f => f.LastWriteTime).First().FullName;

        var fullMessage =
            await File.ReadAllTextAsync(pathToFile);

        fullMessage.ShouldContain($"From: {sender}");
        fullMessage.ShouldContain($"To: {receiver}");
        fullMessage.ShouldContain(messageBody);
        fullMessage.ShouldContain(attachment1Contents);
        fullMessage.ShouldContain($"Content-Type: text/plain; name={attachment1FileName}");
        fullMessage.ShouldContain(attachment2Contents);
        fullMessage.ShouldContain($"Content-Disposition: attachment; filename={attachment2FileName}");
    }
}
