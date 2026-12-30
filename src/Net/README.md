# PosInformatique.Foundations.Net

Provides the `Port` value type for network port numbers. It supports .NET 8, 9, 10 and 11,
trimming and Native AOT.

## Install

```powershell
dotnet add package PosInformatique.Foundations.Net
```

## Port

`Port` represents a port number from 1 to 65535 using `ushort` storage. It supports parsing,
formatting, implicit integer conversions, equality and comparison.

```csharp
using PosInformatique.Foundations.Net;

Port port = 443;
int value = port;
Port parsed = Port.Parse("8080");
bool success = Port.TryParse("invalid", out var result);
```

As with any struct, `default(Port)` has a zero value even though explicit construction and
parsing reject zero. `TryParse` also returns this default value on failure.
