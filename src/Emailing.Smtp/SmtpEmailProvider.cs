//-----------------------------------------------------------------------
// <copyright file="SmtpEmailProvider.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp
{
    using System.Net;
    using System.Net.Sockets;
    using MailKit;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using MimeKit;
    using PosInformatique.Foundations.Net;

    /// <summary>
    /// Implementation of the <see cref="IEmailProvider"/> to send e-mails using SMTP.
    /// </summary>
    public sealed class SmtpEmailProvider : IEmailProvider
    {
        private readonly ISmtpClientFactory smtpClientFactory;

        private readonly string host;

        private readonly Port port;

        private readonly ICredentials? credentials;

        /// <summary>
        /// Initializes a new instance of the <see cref="SmtpEmailProvider"/> class.
        /// </summary>
        /// <param name="smtpClientFactory">The factory used to create an SMTP client for each message.</param>
        /// <param name="host">The host name of the SMTP server.</param>
        /// <param name="port">The port of the SMTP server.</param>
        /// <param name="credentials">The credentials used to authenticate, or <see langword="null"/> for anonymous access.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="smtpClientFactory"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="host"/> is null, empty, or white space.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="port"/> is the default port value.</exception>
        public SmtpEmailProvider(
            ISmtpClientFactory smtpClientFactory,
            string host,
            Port port,
            ICredentials? credentials)
        {
            ArgumentNullException.ThrowIfNull(smtpClientFactory);
            ValidateServer(host, port);

            this.smtpClientFactory = smtpClientFactory;
            this.host = host;
            this.port = port;
            this.credentials = credentials;
        }

        /// <inheritdoc />
        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(message);

            var mimeMessage = new MimeMessage
            {
                Subject = message.Subject,
                Importance = message.Importance switch
                {
                    EmailImportance.Low => MessageImportance.Low,
                    EmailImportance.High => MessageImportance.High,
                    _ => MessageImportance.Normal,
                },
                Body = this.CreateBody(message),
            };

            mimeMessage.From.Add(new MailboxAddress(message.From.DisplayName, message.From.Email.ToString()));
            mimeMessage.To.Add(new MailboxAddress(message.To.DisplayName, message.To.Email.ToString()));

            if (message.ReplyTo is not null)
            {
                mimeMessage.ReplyTo.Add(new MailboxAddress(message.ReplyTo.DisplayName, message.ReplyTo.Email.ToString()));
            }

            using var smtpClient = this.smtpClientFactory.Create();

            try
            {
                await smtpClient.ConnectAsync(this.host, this.port, SecureSocketOptions.Auto, cancellationToken);

                if (this.credentials is not null)
                {
                    await smtpClient.AuthenticateAsync(this.credentials, cancellationToken);
                }

                await smtpClient.SendAsync(mimeMessage, cancellationToken);
                await smtpClient.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception exception) when (exception is
                SmtpCommandException or
                SmtpProtocolException or
                ServiceNotConnectedException or
                ServiceNotAuthenticatedException or
                AuthenticationException or
                System.Security.Authentication.AuthenticationException or
                IOException or
                SocketException)
            {
                throw new EmailProviderException(exception.Message, exception);
            }
        }

        internal static void ValidateServer(string host, Port port)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(host);

            if (port < Port.MinValue)
            {
                throw new ArgumentOutOfRangeException(nameof(port), (int)port, "The port must be between 1 and 65535.");
            }
        }

        private MimeEntity CreateBody(EmailMessage message)
        {
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = message.HtmlContent,
            };

            foreach (var attachment in message.Attachments)
            {
                bodyBuilder.Attachments.Add(
                    attachment.FileName,
                    attachment.Content,
                    ContentType.Parse(attachment.ContentType.ToString()));
            }

            return bodyBuilder.ToMessageBody();
        }
    }
}