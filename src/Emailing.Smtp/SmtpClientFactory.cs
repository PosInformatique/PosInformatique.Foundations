//-----------------------------------------------------------------------
// <copyright file="SmtpClientFactory.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Emailing.Smtp
{
    using MailKit.Net.Smtp;

    internal sealed class SmtpClientFactory : ISmtpClientFactory
    {
        public ISmtpClient Create()
        {
            return new SmtpClient();
        }
    }
}