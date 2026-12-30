# PosInformatique.Foundations.Emailing.Azure

## Changelog

### 1.9.0

#### PosInformatique.Foundations.Emailing.Smtp
- Added a new [package](./src/Emailing.Smtp/README.md) with an SMTP email provider based on MailKit.

#### PosInformatique.Foundations.Net
- Added a new [package](./src/Net/README.md) with the `Port` value type.

#### PosInformatique.Foundations.Net.Json
- Added a new [package](./src/Net.Json/README.md) with a JSON converter for IPv4 and IPv6 addresses.

### 1.8.0

#### PosInformatique.Foundations.Emailing
- Added an optional sender display name to `Email<TModel>` to override the default configured in `EmailingOptions`.
- Added an optional Reply-To contact to `Email<TModel>` and `EmailMessage`.

#### PosInformatique.Foundations.Emailing.Azure
- Added support for the Reply-To contact.

#### PosInformatique.Foundations.Emailing.Graph
- Added support for the Reply-To contact.

#### PosInformatique.Foundations.Emailing.Mailjet
- Added support for the Reply-To contact.
- Fixed message-level Mailjet errors other than 403 being silently ignored. All message-level errors now throw an `EmailProviderException`.

### 1.7.0

#### PosInformatique.Foundations.Bcl
- Added a new [package](./src/Bcl/README.md) with extensions for strings, URIs, time providers, and generic type inspection.

#### PosInformatique.Foundations.Collections
- Added a new [package](./src/Collections/README.md) with collection and sequence extensions, including `AsSequence()` for a single-element sequence.

#### PosInformatique.Foundations.Threading
- Added a new [package](./src/Threading/README.md) with utilities and extensions related to the `System.Threading` APIs of .NET.
- Added `Debouncer` to debounce asynchronous actions with cooperative cancellation.
- Added `SemaphoreSlimExtensions.EnterScopeAsync()` to create an asynchronous `WaitAsync()`/`Release()` scope with cancellation support and idempotent disposal.

### 1.6.0

- Added support of .NET 11.0 for all the packages.

#### PosInformatique.Foundations.EmailAddresses
- EmailAddresses now uses the vendored MimeKit 5.0.0 source code internally for e-mail address parsing and validation.

### 1.5.0

#### PosInformatique.Foundations.Linq.Expressions
- Added a new [package](./src/Linq.Expressions/README.md) with `OrExpressionBuilder<T>` to combine predicates using short-circuiting logical OR.

#### PosInformatique.Foundations.MediaTypes
- Added support for text MIME types:
  - `text/plain`
  - `text/html`
  - `text/csv`
  - `text/rtf`
  - `text/markdown`
  - `text/tab-separated-values`
- Added the `IsText()` extension method.

### 1.4.0

- Added Native AOT support for all packages.

#### PosInformatique.Foundations.Emailing
- Added validation to `IEmailManager.SendAsync<TModel>()` to require at least one recipient. An `ArgumentException` is thrown if the email has no recipients.

#### PosInformatique.Foundations.Emailing.Graph
- Upgraded the minimum required version of the [Microsoft.Graph](https://www.nuget.org/packages/Microsoft.Graph) dependency to 6.0.3 to address security vulnerabilities.

#### PosInformatique.Foundations.EntityFramework.Converters
- Added a new [package](./src/EntityFramework.Converters/README.md) that provides basic value converters for Entity Framework Core:
  - Added the `AssumeUtc()` extension method for `PropertyBuilder<DateTime>` and `PropertyBuilder<DateTime?>` to treat values as UTC when writing to and reading from the database. It sets `DateTime.Kind` to `Utc` without changing the ticks or performing a time zone conversion.
  - Added `EnumToBooleanConverter<TEnum>` to map enum values `0` and `1` to `false` and `true`, respectively, and back again. The enum must contain exactly two distinct values: `0` and `1`.

#### PosInformatique.Foundations.People.EntityFramework
- Added nullable property support for the `IsFirstName()` and `IsLastName()` EF Core extensions.

#### PosInformatique.Foundations.Text.Templating
- Added the `ConstantTextTemplate<TModel>` implementation to generate fixed text.

#### PosInformatique.Foundations.Text.Templating.Scriban
- Upgraded the minimum required version of the [Scriban](https://www.nuget.org/packages/Scriban) dependency to 7.2.2 to address security vulnerabilities.

### 1.3.0

#### PosInformatique.Foundations.Emailing
- Added the support to specify the sender display name.
- Throws a `EmailProviderException` when the email provider fails to send an email.

#### PosInformatique.Foundations.Emailing.Mailjet
- New [email provider](./src/Emailing.Mailjet/README.md) emailing provider to send emails using Mailjet.

#### PosInformatique.Foundations.MediaTypes
- Added support for SVG image MIME type.

### 1.2.0

#### PosInformatique.Foundations.People.AwesomeAssertions
- Added [support with AwesomeAssertions](./src/People.AwesomeAssertions/README.md) to assert the FirstName and LastName value objects.

### 1.1.0

- Added support of .NET 10.0 for all the packages.

#### PosInformatique.Foundations.Emailing
- Added support to send emails with attachments.
- Added a new overload method `EmailRecipientCollection<TModel>.Add(EmailAddress, TModel)`.

#### PosInformatique.Foundations.Emailing.Azure
- Added support to send emails with attachments.
- Upgraded the [Microsoft.Extensions.Azure](https://www.nuget.org/packages/Microsoft.Extensions.Azure) dependency to version 1.13.1 to fix security vulnerabilities.

#### PosInformatique.Foundations.Emailing.Graph
- Added support to send emails with attachments.

#### PosInformatique.Foundations.Text.Templating.Scriban
- Upgraded the [Scriban](https://www.nuget.org/packages/Scriban) dependency to version 7.0.0 to fix security vulnerabilities.

### 1.0.0
- Initial version of the following packages:
  - [PosInformatique.Foundations.EmailAddresses](./src/EmailAddresses/README.md)
  - [PosInformatique.Foundations.EmailAddresses.EntityFramework](./src/EmailAddresses.EntityFramework/README.md)
  - [PosInformatique.Foundations.EmailAddresses.FluentValidation](./src/EmailAddresses.FluentValidation/README.md)
  - [PosInformatique.Foundations.EmailAddresses.Json](./src/EmailAddresses.Json/README.md)
  - [PosInformatique.Foundations.Emailing](./src/Emailing/README.md)
  - [PosInformatique.Foundations.Emailing.Azure](./src/Emailing.Azure/README.md)
  - [PosInformatique.Foundations.Emailing.Graph](./src/Emailing.Graph/README.md)
  - [PosInformatique.Foundations.Emailing.Templates.Razor](./src/Emailing.Templates.Razor/README.md)
  - [PosInformatique.Foundations.MediaTypes](./src/MediaTypes/README.md)
  - [PosInformatique.Foundations.MediaTypes.EntityFramework](./src/MediaTypes.EntityFramework/README.md)
  - [PosInformatique.Foundations.MediaTypes.Json](./src/MediaTypes.Json/README.md)
  - [PosInformatique.Foundations.People](./src/People/README.md)
  - [PosInformatique.Foundations.People.DataAnnotations](./src/People.DataAnnotations/README.md)
  - [PosInformatique.Foundations.People.EntityFramework](./src/People.EntityFramework/README.md)
  - [PosInformatique.Foundations.People.FluentAssertions](./src/People.FluentAssertions/README.md)
  - [PosInformatique.Foundations.People.FluentValidation](./src/People.FluentValidation/README.md)
  - [PosInformatique.Foundations.People.Json](./src/People.Json/README.md)
  - [PosInformatique.Foundations.PhoneNumbers](./src/PhoneNumbers/README.md)
  - [PosInformatique.Foundations.PhoneNumbers.EntityFramework](./src/PhoneNumbers.EntityFramework/README.md)
  - [PosInformatique.Foundations.PhoneNumbers.FluentValidation](./src/PhoneNumbers.FluentValidation/README.md)
  - [PosInformatique.Foundations.PhoneNumbers.Json](./src/PhoneNumbers.Json/README.md)
  - [PosInformatique.Foundations.Text.Templating](./src/Text.Templating/README.md)
  - [PosInformatique.Foundations.Text.Templating.Razor](./src/Text.Templating.Razor/README.md)
  - [PosInformatique.Foundations.Text.Templating.Scriban](./src/Text.Templating.Scriban/README.md)