//-----------------------------------------------------------------------
// <copyright file="SmtpEmailingBuilderExtensions.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Extensions.DependencyInjection
{
    using System.Net;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using PosInformatique.Foundations.Emailing;
    using PosInformatique.Foundations.Emailing.Smtp;
    using PosInformatique.Foundations.Net;

    /// <summary>
    /// Extension methods to configure the SMTP provider for the <see cref="IEmailManager"/>.
    /// </summary>
    public static class SmtpEmailingBuilderExtensions
    {
        /// <summary>
        /// Configures the provider of <see cref="IEmailManager"/> to use SMTP.
        /// </summary>
        /// <param name="builder"><see cref="EmailingBuilder"/> which to configure.</param>
        /// <param name="host">The host name of the SMTP server.</param>
        /// <param name="port">The port of the SMTP server.</param>
        /// <param name="credentials">The credentials used to authenticate, or <see langword="null"/> for anonymous access.</param>
        /// <returns>The <paramref name="builder"/> instance to continue the configuration of the emailing feature.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the <paramref name="builder"/> argument is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when the host is null, empty, or white space.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="port"/> is the default port value.</exception>
        public static EmailingBuilder UseSmtp(
            this EmailingBuilder builder,
            string host,
            Port port,
            ICredentials? credentials = null)
        {
            ArgumentNullException.ThrowIfNull(builder);
            SmtpEmailProvider.ValidateServer(host, port);

            builder.Services.TryAddSingleton<ISmtpClientFactory, SmtpClientFactory>();
            builder.Services.TryAddSingleton<IEmailProvider>(sp =>
                new SmtpEmailProvider(sp.GetRequiredService<ISmtpClientFactory>(), host, port, credentials));

            return builder;
        }
    }
}