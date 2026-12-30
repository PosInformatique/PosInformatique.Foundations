//-----------------------------------------------------------------------
// <copyright file="SmtpEmailingIntegrationTests.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp.Tests
{
    using System.Net;
    using System.Net.Sockets;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using Microsoft.Extensions.DependencyInjection;
    using PosInformatique.Foundations.EmailAddresses;

    public class SmtpEmailingIntegrationTests
    {
        private readonly EmailingIntegrationTestsConfiguration configuration;

        public SmtpEmailingIntegrationTests()
        {
            if (!File.Exists("SmtpEmailingIntegrationTests.local.settings.json"))
            {
                return;
            }

            this.configuration = new EmailingIntegrationTestsConfiguration("SmtpEmailingIntegrationTests.local.settings.json");
        }

        [Fact]
        public async Task SendEmailAsync()
        {
            if (this.configuration is null)
            {
                return;
            }

            await EmailingIntegrationTests.SendEmailAsync(
                emailingBuilder => emailingBuilder.UseSmtp(
                    this.configuration["EMAILING_SMTP_HOST"],
                    int.Parse(this.configuration["EMAILING_SMTP_PORT"]),
                    new NetworkCredential(this.configuration["EMAILING_SMTP_USER_NAME"], this.configuration["EMAILING_SMTP_PASSWORD"])),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_SENDER_EMAIL_ADDRESS"]),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_RECIPIENT_EMAIL_ADDRESS"]),
                manuallyRunOnly: true);
        }

        [Fact]
        public async Task SendEmailAsync_WithWrongUserName()
        {
            if (this.configuration is null)
            {
                return;
            }

            var action = async () => await EmailingIntegrationTests.SendEmailAsync(
                emailingBuilder => emailingBuilder.UseSmtp(
                    this.configuration["EMAILING_SMTP_HOST"],
                    int.Parse(this.configuration["EMAILING_SMTP_PORT"]),
                    new NetworkCredential("wrong-user-name", this.configuration["EMAILING_SMTP_PASSWORD"])),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_SENDER_EMAIL_ADDRESS"]),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_RECIPIENT_EMAIL_ADDRESS"]));

            var exception = await action.Should().ThrowExactlyAsync<EmailProviderException>();

            exception.Which.Message.Should().Be("535: Authentication failed");

            var mailKitException = exception.WithInnerExceptionExactly<AuthenticationException>();

            mailKitException.Which.Message.Should().Be("535: Authentication failed");

            var smtpException = mailKitException.WithInnerExceptionExactly<SmtpCommandException>();

            smtpException.Which.ErrorCode.Should().Be(SmtpErrorCode.UnexpectedStatusCode);
            smtpException.Which.Message.Should().Be("Authentication failed");
        }

        [Fact]
        public async Task SendEmailAsync_WithWrongPassword()
        {
            if (this.configuration is null)
            {
                return;
            }

            var action = async () => await EmailingIntegrationTests.SendEmailAsync(
                emailingBuilder => emailingBuilder.UseSmtp(
                    this.configuration["EMAILING_SMTP_HOST"],
                    int.Parse(this.configuration["EMAILING_SMTP_PORT"]),
                    new NetworkCredential(this.configuration["EMAILING_SMTP_USER_NAME"], "wrong-password")),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_SENDER_EMAIL_ADDRESS"]),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_RECIPIENT_EMAIL_ADDRESS"]));

            var exception = await action.Should().ThrowExactlyAsync<EmailProviderException>();

            exception.Which.Message.Should().Be("535: Authentication failed");

            var mailKitException = exception.WithInnerExceptionExactly<AuthenticationException>();

            mailKitException.Which.Message.Should().Be("535: Authentication failed");

            var smtpException = mailKitException.WithInnerExceptionExactly<SmtpCommandException>();

            smtpException.Which.ErrorCode.Should().Be(SmtpErrorCode.UnexpectedStatusCode);
            smtpException.Which.Message.Should().Be("Authentication failed");
        }

        [Fact]
        public async Task SendEmailAsync_WithWrongHost()
        {
            if (this.configuration is null)
            {
                return;
            }

            var action = async () => await EmailingIntegrationTests.SendEmailAsync(
                emailingBuilder => emailingBuilder.UseSmtp(
                    "wrong-host",
                    int.Parse(this.configuration["EMAILING_SMTP_PORT"]),
                    new NetworkCredential(this.configuration["EMAILING_SMTP_USER_NAME"], this.configuration["EMAILING_SMTP_PASSWORD"])),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_SENDER_EMAIL_ADDRESS"]),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_RECIPIENT_EMAIL_ADDRESS"]));

            var exception = await action.Should().ThrowExactlyAsync<EmailProviderException>();

            exception.Which.Message.Should().Be("No such host is known.");

            var socketException = exception.WithInnerExceptionExactly<SocketException>();

            socketException.Which.ErrorCode.Should().Be(11001);
            socketException.Which.Message.Should().Be("No such host is known.");
        }

        [Fact]
        public async Task SendEmailAsync_WithWrongPort()
        {
            if (this.configuration is null)
            {
                return;
            }

            var action = async () => await EmailingIntegrationTests.SendEmailAsync(
                emailingBuilder => emailingBuilder.UseSmtp(
                    this.configuration["EMAILING_SMTP_HOST"],
                    1234,
                    new NetworkCredential(this.configuration["EMAILING_SMTP_USER_NAME"], this.configuration["EMAILING_SMTP_PASSWORD"])),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_SENDER_EMAIL_ADDRESS"]),
                EmailAddress.Parse(this.configuration["EMAILING_SMTP_RECIPIENT_EMAIL_ADDRESS"]));

            var exception = await action.Should().ThrowExactlyAsync<EmailProviderException>();

            exception.Which.Message.Should().Be("A connection attempt failed because the connected party did not properly respond after a period of time, or established connection failed because connected host has failed to respond.");

            var socketException = exception.WithInnerExceptionExactly<SocketException>();

            socketException.Which.ErrorCode.Should().Be(10060);
            socketException.Which.Message.Should().Be("A connection attempt failed because the connected party did not properly respond after a period of time, or established connection failed because connected host has failed to respond.");
        }
    }
}