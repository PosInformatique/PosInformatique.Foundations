//-----------------------------------------------------------------------
// <copyright file="IPAddressJsonConverterTest.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Net.Json.Tests
{
    using System.Net;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class IPAddressJsonConverterTest
    {
        [Theory]
        [InlineData("192.0.2.1")]
        [InlineData("2001:db8::1")]
        [InlineData("fe80::1%12")]
        public void SerializationAndDeserialization(string value)
        {
            var options = new JsonSerializerOptions().AddNetConverters();
            var address = IPAddress.Parse(value);

            var json = JsonSerializer.Serialize(address, options);

            json.Should().Be($"\"{value}\"");
            JsonSerializer.Deserialize<IPAddress>(json, options).Should().Be(address);
        }

        [Fact]
        public void NullValues()
        {
            var options = new JsonSerializerOptions().AddNetConverters();

            JsonSerializer.Serialize<IPAddress>(null, options).Should().Be("null");
            JsonSerializer.Deserialize<IPAddress>("null", options).Should().BeNull();
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-an-address")]
        [InlineData("256.0.0.1")]
        public void Deserialization_WithInvalidAddress(string value)
        {
            var options = new JsonSerializerOptions().AddNetConverters();
            var json = JsonSerializer.Serialize(value);

            var act = () => JsonSerializer.Deserialize<IPAddress>(json, options);

            act.Should().ThrowExactly<JsonException>().WithMessage($"'{value}' is not a valid IP address.");
        }

        [Theory]
        [InlineData("42")]
        [InlineData("true")]
        [InlineData("{}")]
        [InlineData("[]")]
        public void Deserialization_WithInvalidJsonType(string json)
        {
            var options = new JsonSerializerOptions().AddNetConverters();
            var act = () => JsonSerializer.Deserialize<IPAddress>(json, options);

            act.Should().ThrowExactly<JsonException>();
        }

        [Fact]
        public void ConverterAttribute()
        {
            var value = new Server { Address = IPAddress.Parse("192.0.2.1") };

            var json = JsonSerializer.Serialize(value);

            json.Should().Be("{\"Address\":\"192.0.2.1\"}");
            JsonSerializer.Deserialize<Server>(json).Address.Should().Be(value.Address);
        }

        private class Server
        {
            [JsonConverter(typeof(IPAddressJsonConverter))]
            public IPAddress Address { get; set; }
        }
    }
}