# PosInformatique.Foundations.Net.Json

[![NuGet version](https://img.shields.io/nuget/v/PosInformatique.Foundations.Net.Json)](https://www.nuget.org/packages/PosInformatique.Foundations.Net.Json/)

Provides a `System.Text.Json` converter for `System.Net.IPAddress`.
IPv4 and IPv6 addresses are represented as JSON strings. Deserialization uses
`IPAddress.TryParse` and throws `JsonException` for invalid addresses or JSON types.
JSON `null` values are supported.

## Install

```powershell
dotnet add package PosInformatique.Foundations.Net.Json
```

## Usage

Register the converter for all `IPAddress` values:

```csharp
using System.Net;
using System.Text.Json;

var options = new JsonSerializerOptions().AddNetConverters();
var json = JsonSerializer.Serialize(IPAddress.Parse("192.0.2.1"), options);
// "192.0.2.1"

var address = JsonSerializer.Deserialize<IPAddress>("\"2001:db8::1\"", options);
```

Alternatively, apply the converter to an individual property:

```csharp
using System.Net;
using System.Text.Json.Serialization;
using PosInformatique.Foundations.Net.Json;

public class Server
{
    [JsonConverter(typeof(IPAddressJsonConverter))]
    public IPAddress? Address { get; set; }
}
```
