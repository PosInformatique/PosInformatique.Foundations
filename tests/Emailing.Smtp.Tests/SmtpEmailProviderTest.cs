//-----------------------------------------------------------------------
// <copyright file="SmtpEmailProviderTest.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp.Tests
{
    using System.Net;
    using MailKit;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using MimeKit;
    using PosInformatique.Foundations.EmailAddresses;
    using PosInformatique.Foundations.Net;

    public class SmtpEmailProviderTest
    {
        [Theory]
        [InlineData(EmailImportance.Low, MessageImportance.Low, null, null)]
        [InlineData(EmailImportance.Normal, MessageImportance.Normal, "reply@domain.com", "Reply contact")]
        [InlineData(EmailImportance.High, MessageImportance.High, "support@domain.com", "")]
        public async Task SendAsync_WithAttachments(EmailImportance importance, MessageImportance expectedImportance, string replyToEmailAddress, string replyToName)
        {
            var cancellationToken = new CancellationTokenSource().Token;
            var from = new EmailContact(EmailAddress.Parse("sender@domain.com"), "The sender");
            var to = new EmailContact(EmailAddress.Parse("recipient@domain.com"), "The recipient");
            var attachment = new EmailAttachment("Attachment.pdf", PosInformatique.Foundations.MediaTypes.MimeTypes.Application.Pdf, new MemoryStream([1, 2, 3]));
            var message = new EmailMessage(from, to, "The subject", "<p>The HTML content</p>")
            {
                Attachments = { attachment },
                Importance = importance,
            };

            if (replyToEmailAddress is not null)
            {
                message.ReplyTo = new EmailContact(EmailAddress.Parse(replyToEmailAddress), replyToName);
            }

            var smtpClient = new Mock<ISmtpClient>(MockBehavior.Strict);
            var smtpClientFactory = new Mock<ISmtpClientFactory>(MockBehavior.Strict);
            smtpClientFactory.Setup(f => f.Create()).Returns(smtpClient.Object);
            var credentials = Mock.Of<ICredentials>(MockBehavior.Strict);
            smtpClient.Setup(c => c.Dispose());
            smtpClient.Setup(c => c.ConnectAsync("smtp.example.com", 587, SecureSocketOptions.Auto, cancellationToken))
                .Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.AuthenticateAsync(credentials, cancellationToken))
                .Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.SendAsync(It.IsAny<MimeMessage>(), cancellationToken, null))
                .Callback((MimeMessage mimeMessage, CancellationToken _, ITransferProgress _) =>
                {
                    mimeMessage.Subject.Should().Be("The subject");
                    mimeMessage.HtmlBody.Should().Be("<p>The HTML content</p>");
                    mimeMessage.Importance.Should().Be(expectedImportance);
                    var sender = mimeMessage.From.Mailboxes.Should().ContainSingle().Which;
                    sender.Name.Should().Be("The sender");
                    sender.Address.Should().Be("sender@domain.com");
                    var recipient = mimeMessage.To.Mailboxes.Should().ContainSingle().Which;
                    recipient.Name.Should().Be("The recipient");
                    recipient.Address.Should().Be("recipient@domain.com");
                    mimeMessage.ReplyTo.Mailboxes.Should().HaveCount(replyToEmailAddress is null ? 0 : 1);
                    if (replyToEmailAddress is not null)
                    {
                        var replyTo = mimeMessage.ReplyTo.Mailboxes.Single();
                        replyTo.Name.Should().Be(replyToName);
                        replyTo.Address.Should().Be(replyToEmailAddress);
                    }

                    var mimeAttachment = mimeMessage.Attachments.Should().ContainSingle().Which.Should().BeOfType<MimePart>().Subject;
                    mimeAttachment.FileName.Should().Be("Attachment.pdf");
                    mimeAttachment.ContentType.MimeType.Should().Be("application/pdf");
                    using var attachmentContent = new MemoryStream();
                    mimeAttachment.Content.DecodeTo(attachmentContent);
                    attachmentContent.ToArray().Should().Equal([1, 2, 3]);
                })
                .ReturnsAsync("250 OK");
            smtpClient.Setup(c => c.DisconnectAsync(true, cancellationToken))
                .Returns(Task.CompletedTask);

            var provider = new SmtpEmailProvider(
                smtpClientFactory.Object,
                "smtp.example.com",
                587,
                credentials);

            await provider.SendAsync(message, cancellationToken);

            smtpClient.VerifyAll();
            smtpClientFactory.VerifyAll();
            attachment.Content.CanRead.Should().BeTrue();
        }

        [Theory]
        [InlineData(1)]
        [InlineData(25)]
        [InlineData(65535)]
        public async Task SendAsync_WithoutAuthentication(int portNumber)
        {
            var cancellationToken = new CancellationTokenSource().Token;
            var smtpClient = new Mock<ISmtpClient>(MockBehavior.Strict);
            var smtpClientFactory = new Mock<ISmtpClientFactory>(MockBehavior.Strict);
            smtpClientFactory.Setup(f => f.Create()).Returns(smtpClient.Object);
            smtpClient.Setup(c => c.Dispose());
            smtpClient.Setup(c => c.ConnectAsync("smtp.example.com", portNumber, SecureSocketOptions.Auto, cancellationToken))
                .Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.SendAsync(It.Is<MimeMessage>(m => m.Subject == "The subject"), cancellationToken, null))
                .ReturnsAsync("250 OK");
            smtpClient.Setup(c => c.DisconnectAsync(true, cancellationToken))
                .Returns(Task.CompletedTask);

            var provider = new SmtpEmailProvider(
                smtpClientFactory.Object,
                "smtp.example.com",
                portNumber,
                null);
            var message = new EmailMessage(
                new EmailContact(EmailAddress.Parse("sender@domain.com"), string.Empty),
                new EmailContact(EmailAddress.Parse("recipient@domain.com"), string.Empty),
                "The subject",
                "The HTML content");

            await provider.SendAsync(message, cancellationToken);

            smtpClient.VerifyAll();
            smtpClientFactory.VerifyAll();
        }

        [Fact]
        public async Task SendAsync_WithTransportException()
        {
            var cancellationToken = new CancellationTokenSource().Token;
            var transportException = new SmtpProtocolException("The SMTP server is unavailable.");
            var smtpClient = new Mock<ISmtpClient>(MockBehavior.Strict);
            var smtpClientFactory = new Mock<ISmtpClientFactory>(MockBehavior.Strict);
            smtpClientFactory.Setup(f => f.Create()).Returns(smtpClient.Object);
            smtpClient.Setup(c => c.Dispose());
            smtpClient.Setup(c => c.ConnectAsync("smtp.example.com", 587, SecureSocketOptions.Auto, cancellationToken))
                .ThrowsAsync(transportException);

            var provider = new SmtpEmailProvider(
                smtpClientFactory.Object,
                "smtp.example.com",
                587,
                null);
            var message = new EmailMessage(
                new EmailContact(EmailAddress.Parse("sender@domain.com"), string.Empty),
                new EmailContact(EmailAddress.Parse("recipient@domain.com"), string.Empty),
                "The subject",
                "The HTML content");

            await provider.Invoking(p => p.SendAsync(message, cancellationToken))
                .Should().ThrowExactlyAsync<EmailProviderException>()
                .WithMessage("The SMTP server is unavailable.")
                .Where(e => e.InnerException == transportException);

            smtpClient.VerifyAll();
            smtpClientFactory.VerifyAll();
        }

        [Fact]
        public async Task SendAsync_WithNullMessage()
        {
            var factory = Mock.Of<ISmtpClientFactory>(MockBehavior.Strict);
            var provider = new SmtpEmailProvider(factory, "smtp.example.com", 587, null);

            await provider.Invoking(p => p.SendAsync(null, default))
                .Should().ThrowExactlyAsync<ArgumentNullException>()
                .WithParameterName("message");
        }

        [Fact]
        public void Constructor_WithNullFactory()
        {
            var act = () => new SmtpEmailProvider(null, "smtp.example.com", 587, null);

            act.Should().ThrowExactly<ArgumentNullException>()
                .WithParameterName("smtpClientFactory");
        }

        [Fact]
        public async Task SendAsync_WithDefaultPort()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            var smtpClient = new Mock<ISmtpClient>(MockBehavior.Strict);
            var factory = new Mock<ISmtpClientFactory>(MockBehavior.Strict);
            factory.Setup(f => f.Create()).Returns(smtpClient.Object);
            smtpClient.Setup(c => c.ConnectAsync("smtp.example.com", 1, SecureSocketOptions.Auto, cancellationToken)).Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.SendAsync(It.Is<MimeMessage>(m => m.Subject == "The subject"), cancellationToken, null)).ReturnsAsync("250 OK");
            smtpClient.Setup(c => c.DisconnectAsync(true, cancellationToken)).Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.Dispose());
            var provider = new SmtpEmailProvider(factory.Object, "smtp.example.com", default(Port), null);
            var message = new EmailMessage(
                new EmailContact(EmailAddress.Parse("sender@domain.com"), string.Empty),
                new EmailContact(EmailAddress.Parse("recipient@domain.com"), string.Empty),
                "The subject",
                "The HTML content");

            await provider.SendAsync(message, cancellationToken);

            smtpClient.VerifyAll();
            factory.VerifyAll();
        }
    }
}