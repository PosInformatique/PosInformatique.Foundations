//-----------------------------------------------------------------------
// <copyright file="PortTest.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Net.Tests
{
    using System.Globalization;

    public class PortTest
    {
        [Theory]
        [InlineData(1)]
        [InlineData(80)]
        [InlineData(65535)]
        public void Constructor(int value)
        {
            var port = new Port(value);

            ((int)port).Should().Be(value);
        }

        [Fact]
        public void DefaultValue()
        {
            var port = default(Port);

            ((int)port).Should().Be(1);
            port.Should().Be(Port.MinValue);
            port.Should().Be(new Port(1));
            port.GetHashCode().Should().Be(new Port(1).GetHashCode());
            port.CompareTo(new Port(2)).Should().BeNegative();
            port.ToString().Should().Be("1");
            port.As<IFormattable>().ToString("D5", CultureInfo.InvariantCulture).Should().Be("00001");
            ((int)(new Port[1])[0]).Should().Be(1);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(65536)]
        public void Constructor_InvalidValue(int value)
        {
            Action act = () => new Port(value);

            act.Should().ThrowExactly<ArgumentOutOfRangeException>()
                .WithParameterName("value");
        }

        [Fact]
        public void ImplicitConversionFromInt()
        {
            Port port = 443;

            port.Should().Be(new Port(443));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(65536)]
        public void ImplicitConversionFromInt_InvalidValue(int value)
        {
            Action act = () =>
            {
                Port port = value;
                GC.KeepAlive(port);
            };

            act.Should().ThrowExactly<ArgumentOutOfRangeException>()
                .WithParameterName("value");
        }

        [Fact]
        public void ImplicitConversionToInt()
        {
            var port = new Port(443);
            int value = port;

            value.Should().Be(443);
        }

        [Theory]
        [InlineData("1", 1)]
        [InlineData("80", 80)]
        [InlineData("65535", 65535)]
        public void Parse(string value, int expected)
        {
            var port = Port.Parse(value);

            ((int)port).Should().Be(expected);
            port.ToString().Should().Be(expected.ToString(CultureInfo.InvariantCulture));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("-1")]
        [InlineData("0")]
        [InlineData("65536")]
        [InlineData("invalid")]
        public void Parse_InvalidValue(string value)
        {
            Action act = () =>
            {
                if (value is null)
                {
                    Port.Parse(null);
                }
                else
                {
                    Port.Parse(value);
                }
            };

            if (value is null)
            {
                act.Should().ThrowExactly<ArgumentNullException>()
                    .WithParameterName("s");
            }
            else
            {
                act.Should().ThrowExactly<FormatException>();
            }
        }

        [Theory]
        [InlineData("1", 1)]
        [InlineData("80", 80)]
        [InlineData("65535", 65535)]
        public void TryParse(string value, int expected)
        {
            var result = Port.TryParse(value, out var port);

            result.Should().BeTrue();
            ((int)port).Should().Be(expected);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("-1")]
        [InlineData("0")]
        [InlineData("65536")]
        [InlineData("invalid")]
        public void TryParse_InvalidValue(string value)
        {
            var result = Port.TryParse(value, out var port);

            result.Should().BeFalse();
            port.Should().Be(default(Port));
            ((int)port).Should().Be(1);
        }

        [Fact]
        public void TryParse_InvalidValue_ThroughSpanAndIParsable()
        {
            Port.TryParse("invalid".AsSpan(), out var spanResult).Should().BeFalse();
            CallTryParse<Port>("invalid", CultureInfo.InvariantCulture, out var genericResult).Should().BeFalse();

            ((int)spanResult).Should().Be(1);
            ((int)genericResult).Should().Be(1);
        }

        [Fact]
        public void IParsable()
        {
            var port = CallParse<Port>("443", CultureInfo.InvariantCulture);

            ((int)port).Should().Be(443);
        }

        [Fact]
        public void IFormattable()
        {
            Port port = 443;

            port.As<IFormattable>().ToString("D5", CultureInfo.InvariantCulture).Should().Be("00443");
        }

        [Fact]
        public void MinValue()
        {
            ((int)Port.MinValue).Should().Be(1);
        }

        [Fact]
        public void MaxValue()
        {
            ((int)Port.MaxValue).Should().Be(65535);
        }

        [Theory]
        [InlineData(80, 80, true)]
        [InlineData(80, 443, false)]
        [InlineData(443, 80, false)]
        public void EqualOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left == right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, false)]
        [InlineData(80, 443, true)]
        [InlineData(443, 80, true)]
        public void NotEqualOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left != right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, false)]
        [InlineData(80, 443, true)]
        [InlineData(443, 80, false)]
        public void LessThanOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left < right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, false)]
        [InlineData(80, 443, false)]
        [InlineData(443, 80, true)]
        public void GreaterThanOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left > right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, true)]
        [InlineData(80, 443, true)]
        [InlineData(443, 80, false)]
        public void LessThanOrEqualOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left <= right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, true)]
        [InlineData(80, 443, false)]
        [InlineData(443, 80, true)]
        public void GreaterThanOrEqualOperator(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            (left >= right).Should().Be(expected);
        }

        [Theory]
        [InlineData(80, 80, 0)]
        [InlineData(80, 443, -1)]
        [InlineData(443, 80, 1)]
        public void CompareTo(int leftValue, int rightValue, int expectedSign)
        {
            Port left = leftValue;
            Port right = rightValue;

            Math.Sign(left.CompareTo(right)).Should().Be(expectedSign);
        }

        [Theory]
        [InlineData(80, 80, true)]
        [InlineData(80, 443, false)]
        public void EqualsPort(int leftValue, int rightValue, bool expected)
        {
            Port left = leftValue;
            Port right = rightValue;

            left.Equals(right).Should().Be(expected);
        }

        private static T CallParse<T>(string value, IFormatProvider provider)
            where T : IParsable<T>
        {
            return T.Parse(value, provider);
        }

        private static bool CallTryParse<T>(string value, IFormatProvider provider, out T result)
            where T : IParsable<T>
        {
            return T.TryParse(value, provider, out result);
        }
    }
}