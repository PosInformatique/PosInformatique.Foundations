//-----------------------------------------------------------------------
// <copyright file="SmtpEmailingBuilderExtensionsTest.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp.Tests
{
    using System.Net;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using Microsoft.Extensions.DependencyInjection;
    using MimeKit;
    using PosInformatique.Foundations.EmailAddresses;
    using PosInformatique.Foundations.Net;

    public class SmtpEmailingBuilderExtensionsTest
    {
        [Fact]
        public void UseSmtp()
        {
            var services = new ServiceCollection();
            var builder = new EmailingBuilder(services);

            builder.UseSmtp("smtp.example.com", 587, new NetworkCredential("smtp-user", "smtp-password"))
                .Should().BeSameAs(builder);

            using var serviceProvider = services.BuildServiceProvider();
            serviceProvider.GetRequiredService<IEmailProvider>().Should().BeOfType<SmtpEmailProvider>();
            serviceProvider.GetRequiredService<IEmailProvider>().Should().BeSameAs(serviceProvider.GetRequiredService<IEmailProvider>());
            serviceProvider.GetRequiredService<ISmtpClientFactory>().Should().BeOfType<SmtpClientFactory>();
            serviceProvider.GetRequiredService<ISmtpClientFactory>().Should().BeSameAs(serviceProvider.GetRequiredService<ISmtpClientFactory>());
        }

        [Fact]
        public void UseSmtp_WithNullBuilder()
        {
            var act = () => SmtpEmailingBuilderExtensions.UseSmtp(null, "smtp.example.com", 587);

            act.Should().ThrowExactly<ArgumentNullException>()
                .WithParameterName("builder");
        }

        [Fact]
        public void UseSmtp_WithDefaultPort()
        {
            var builder = new EmailingBuilder(new ServiceCollection());

            builder.UseSmtp("smtp.example.com", default(Port));

            using var serviceProvider = builder.Services.BuildServiceProvider();
            serviceProvider.GetRequiredService<IEmailProvider>().Should().BeOfType<SmtpEmailProvider>();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task UseSmtp_UsesRegisteredFactoryAndCredentials(bool authenticated)
        {
            var credentials = authenticated ? Mock.Of<ICredentials>(MockBehavior.Strict) : null;
            var token = new CancellationTokenSource().Token;
            var smtpClient = new Mock<ISmtpClient>(MockBehavior.Strict);
            smtpClient.Setup(c => c.ConnectAsync("smtp.example.com", 587, SecureSocketOptions.Auto, token)).Returns(Task.CompletedTask);
            if (credentials is not null)
            {
                smtpClient.Setup(c => c.AuthenticateAsync(credentials, token)).Returns(Task.CompletedTask);
            }

            smtpClient.Setup(c => c.SendAsync(It.Is<MimeMessage>(m => m.Subject == "Subject"), token, null)).ReturnsAsync("OK");
            smtpClient.Setup(c => c.DisconnectAsync(true, token)).Returns(Task.CompletedTask);
            smtpClient.Setup(c => c.Dispose());
            var factory = new Mock<ISmtpClientFactory>(MockBehavior.Strict);
            factory.Setup(f => f.Create()).Returns(smtpClient.Object);
            var services = new ServiceCollection();
            services.AddSingleton(factory.Object);
            var builder = new EmailingBuilder(services);

            if (authenticated)
            {
                builder.UseSmtp("smtp.example.com", 587, credentials);
            }
            else
            {
                builder.UseSmtp("smtp.example.com", 587);
            }

            using var serviceProvider = services.BuildServiceProvider();
            var message = new EmailMessage(
                new EmailContact(EmailAddress.Parse("sender@domain.com"), string.Empty),
                new EmailContact(EmailAddress.Parse("recipient@domain.com"), string.Empty),
                "Subject",
                "Content");

            await serviceProvider.GetRequiredService<IEmailProvider>().SendAsync(message, token);

            factory.VerifyAll();
            smtpClient.VerifyAll();
        }

        [Fact]
        public void UseSmtp_RejectsInvalidServer()
        {
            var builder = new EmailingBuilder(new ServiceCollection());

            var invalidHost = () => builder.UseSmtp(" ", 587);
            invalidHost.Should().ThrowExactly<ArgumentException>().WithParameterName("host");
        }

        [Fact]
        public void RegisteredFactory_CreatesIndependentClients()
        {
            var services = new ServiceCollection();
            new EmailingBuilder(services).UseSmtp("smtp.example.com", 587);
            using var serviceProvider = services.BuildServiceProvider();
            var factory = serviceProvider.GetRequiredService<ISmtpClientFactory>();

            using var first = factory.Create();
            using var second = factory.Create();

            first.Should().BeOfType<SmtpClient>();
            second.Should().NotBeSameAs(first);
        }
    }
}