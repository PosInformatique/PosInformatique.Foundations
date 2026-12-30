# PosInformatique.Foundations.Emailing.Smtp

[![NuGet version](https://img.shields.io/nuget/v/PosInformatique.Foundations.Emailing.Smtp)](https://www.nuget.org/packages/PosInformatique.Foundations.Emailing.Smtp/)
[![NuGet downloads](https://img.shields.io/nuget/dt/PosInformatique.Foundations.Emailing.Smtp)](https://www.nuget.org/packages/PosInformatique.Foundations.Emailing.Smtp/)

## Introduction

[PosInformatique.Foundations.Emailing.Smtp](https://www.nuget.org/packages/PosInformatique.Foundations.Emailing.Smtp/) provides an `IEmailProvider`
implementation for [PosInformatique.Foundations.Emailing](https://www.nuget.org/packages/PosInformatique.Foundations.Emailing/)
using [MailKit](https://github.com/jstedfast/MailKit) to send emails through an SMTP server.

## Install

```powershell
dotnet add package PosInformatique.Foundations.Emailing.Smtp
```

## Configuration

Configure the SMTP server host, port, and optional credentials with `UseSmtp`:

```csharp
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using PosInformatique.Foundations.EmailAddresses;
using PosInformatique.Foundations.Net;

var services = new ServiceCollection();

services
    .AddEmailing(options =>
    {
        options.SenderEmailAddress = EmailAddress.Parse("no-reply@myapp.com");
        // Register your templates here...
    })
    .UseSmtp(
        host: "smtp.example.com",
        port: Port.Parse(configuration["Smtp:Port"]),
        credentials: new NetworkCredential(configuration["Smtp:UserName"], configuration["Smtp:Password"]));
```

When authentication is not required, omit `credentials` or set it to `null`.
The port is a `Port` value; integer values can also be passed through its implicit conversion.
Valid port numbers range from 1 to 65535. The default `Port` value represents port 1.
MailKit automatically selects the connection security: port 465 uses TLS on connection;
other ports use STARTTLS when the server offers it and otherwise remain unencrypted.
This automatic mode does not enforce TLS.
`UseSmtp` registers a singleton `ISmtpClientFactory`. An existing registration is preserved,
allowing applications to supply their own factory.

## Features

- Sends HTML email using SMTP with MailKit.
- Supports sender and recipient display names, Reply-To, importance, and attachments.
- Supports optional SMTP authentication and cancellation.
- Wraps SMTP transport errors in `EmailProviderException`.

## Links

- [NuGet package: Emailing (core library)](https://www.nuget.org/packages/PosInformatique.Foundations.Emailing/)
- [MailKit](https://github.com/jstedfast/MailKit)
- [Source code](https://github.com/PosInformatique/PosInformatique.Foundations)
