//-----------------------------------------------------------------------
// <copyright file="ISmtpClientFactory.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp
{
    using MailKit.Net.Smtp;

    /// <summary>
    /// Creates SMTP clients used to send e-mails.
    /// </summary>
    public interface ISmtpClientFactory
    {
        /// <summary>
        /// Creates a new SMTP client.
        /// </summary>
        /// <returns>A new SMTP client, disposed by the caller.</returns>
        ISmtpClient Create();
    }
}