using Enigmatry.Entry.Core.Settings;
using Enigmatry.Entry.Email.MailKit;
using MimeKit;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.Email.Tests;

[Category("unit")]
internal class MimeMessageExtensionsFixture
{
    private const string Body = "<html><body><p>Tom &amp; Jerry&#x27;s &lt;b&gt;offer&lt;/b&gt;</p></body></html>";

    private readonly SmtpSettings _settings = new() { From = "sender@enigmatry.com" };

    [Test]
    public void PlainTextPartDecodesHtmlEntities()
    {
        using var message = new MimeMessage();

        message.SetEmailData(new EmailMessage("receiver@enigmatry.com", "subject", Body), _settings);

        message.TextBody.ShouldBe("Tom & Jerry's <b>offer</b>");
    }

    [Test]
    public void HtmlPartKeepsHtmlEntities()
    {
        using var message = new MimeMessage();

        message.SetEmailData(new EmailMessage("receiver@enigmatry.com", "subject", Body), _settings);

        message.HtmlBody.ShouldBe(Body);
    }
}
