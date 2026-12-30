//-----------------------------------------------------------------------
// <copyright file="NetJsonSerializerOptionsExtensionsTest.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Text.Json.Tests
{
    using PosInformatique.Foundations.Net.Json;

    public class NetJsonSerializerOptionsExtensionsTest
    {
        [Fact]
        public void AddNetConverters()
        {
            var options = new JsonSerializerOptions();

            options.AddNetConverters().Should().BeSameAs(options);
            options.AddNetConverters();

            options.Converters.Should().ContainSingle().Which.Should().BeOfType<IPAddressJsonConverter>();
        }

        [Fact]
        public void AddNetConverters_WithExistingConverter()
        {
            var converter = new IPAddressJsonConverter();

            var options = new JsonSerializerOptions();
            options.Converters.Add(converter);

            options.AddNetConverters();

            options.Converters.Should().ContainSingle().Which.Should().BeSameAs(converter);
        }

        [Fact]
        public void AddNetConverters_WithNullArgument()
        {
            var act = () => NetJsonSerializerOptionsExtensions.AddNetConverters(null);

            act.Should().ThrowExactly<ArgumentNullException>().WithParameterName("options");
        }
    }
}