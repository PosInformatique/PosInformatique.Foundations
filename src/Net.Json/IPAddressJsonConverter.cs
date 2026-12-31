//-----------------------------------------------------------------------
// <copyright file="IPAddressJsonConverter.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Net.Json
{
    using System.Net;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Converts an <see cref="IPAddress"/> to and from a JSON string.
    /// </summary>
    public sealed class IPAddressJsonConverter : JsonConverter<IPAddress>
    {
        /// <inheritdoc />
        public override IPAddress? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("An IP address must be a JSON string.");
            }

            var input = reader.GetString();

            if (!IPAddress.TryParse(input, out var address))
            {
                throw new JsonException($"'{input}' is not a valid IP address.");
            }

            return address;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, IPAddress value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}