//-----------------------------------------------------------------------
// <copyright file="Port.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace PosInformatique.Foundations.Net
{
    using System.Globalization;

    /// <summary>
    /// Represents an RFC 6335 network port number.
    /// </summary>
    /// <remarks>The default value represents port 1.</remarks>
    public readonly struct Port : IComparable<Port>, IEquatable<Port>, IFormattable, IParsable<Port>
    {
        // Store the port minus one so the zero-initialized struct represents port 1.
        private readonly ushort value;

        /// <summary>
        /// Initializes a new instance of the <see cref="Port"/> struct.
        /// </summary>
        /// <param name="value">The port number.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="value"/> is less than 1 or greater than 65535.
        /// </exception>
        public Port(int value)
        {
            if (value is < 1 or > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The port must be between 1 and 65535.");
            }

            this.value = (ushort)(value - 1);
        }

        /// <summary>
        /// Gets the minimum valid port number.
        /// </summary>
        public static Port MinValue { get; } = new Port(1);

        /// <summary>
        /// Gets the maximum valid port number.
        /// </summary>
        public static Port MaxValue { get; } = new Port(ushort.MaxValue);

        /// <summary>
        /// Implicitly converts an integer to a <see cref="Port"/>.
        /// </summary>
        /// <param name="value">The port number.</param>
        /// <returns>The corresponding <see cref="Port"/> value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="value"/> is less than 1 or greater than 65535.
        /// </exception>
        public static implicit operator Port(int value)
        {
            return new Port(value);
        }

        /// <summary>
        /// Implicitly converts a <see cref="Port"/> to an integer.
        /// </summary>
        /// <param name="port">The port value.</param>
        /// <returns>The port number.</returns>
        public static implicit operator int(Port port)
        {
            return port.value + 1;
        }

        /// <summary>
        /// Determines whether two port values are equal.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if the ports are equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator ==(Port left, Port right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines whether two port values are different.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if the ports are different; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(Port left, Port right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Determines whether one port value is less than another.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is less than <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
        public static bool operator <(Port left, Port right)
        {
            return left.value < right.value;
        }

        /// <summary>
        /// Determines whether one port value is greater than another.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is greater than <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
        public static bool operator >(Port left, Port right)
        {
            return left.value > right.value;
        }

        /// <summary>
        /// Determines whether one port value is less than or equal to another.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is less than or equal to <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
        public static bool operator <=(Port left, Port right)
        {
            return left.value <= right.value;
        }

        /// <summary>
        /// Determines whether one port value is greater than or equal to another.
        /// </summary>
        /// <param name="left">The first port to compare.</param>
        /// <param name="right">The second port to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
        public static bool operator >=(Port left, Port right)
        {
            return left.value >= right.value;
        }

        /// <summary>
        /// Parses a decimal port number.
        /// </summary>
        /// <param name="s">The string containing the port number.</param>
        /// <returns>A parsed <see cref="Port"/> value.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="s"/> is <see langword="null"/>.</exception>
        /// <exception cref="FormatException">Thrown when <paramref name="s"/> is not a valid port number.</exception>
        public static Port Parse(string s)
        {
            ArgumentNullException.ThrowIfNull(s);

            return ParseCore(s.AsSpan(), CultureInfo.InvariantCulture);
        }

        /// <inheritdoc/>
        static Port IParsable<Port>.Parse(string s, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);

            return ParseCore(s.AsSpan(), provider);
        }

        /// <inheritdoc/>
        static bool IParsable<Port>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Port result)
        {
            return TryParseCore(s.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Attempts to parse a decimal port number.
        /// </summary>
        /// <param name="s">The string containing the port number.</param>
        /// <param name="result">The parsed port, or the default value (port 1) if parsing fails.</param>
        /// <returns><see langword="true"/> if parsing succeeds; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse([NotNullWhen(true)] string? s, out Port result)
        {
            return TryParseCore(s.AsSpan(), CultureInfo.InvariantCulture, out result);
        }

        /// <summary>
        /// Attempts to parse a decimal port number from a character span.
        /// </summary>
        /// <param name="s">The span containing the port number.</param>
        /// <param name="result">The parsed port, or the default value (port 1) if parsing fails.</param>
        /// <returns><see langword="true"/> if parsing succeeds; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(ReadOnlySpan<char> s, out Port result)
        {
            return TryParseCore(s, CultureInfo.InvariantCulture, out result);
        }

        /// <inheritdoc/>
        public int CompareTo(Port other)
        {
            return this.value.CompareTo(other.value);
        }

        /// <inheritdoc/>
        public bool Equals(Port other)
        {
            return this.value == other.value;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            return obj is Port port && this.Equals(port);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return this.value.GetHashCode();
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return this.ToString(null, CultureInfo.InvariantCulture);
        }

        /// <inheritdoc/>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return ((ushort)(this.value + 1)).ToString(format, formatProvider);
        }

        private static Port ParseCore(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            if (!TryParseCore(s, provider, out var result))
            {
                throw new FormatException("The specified value is not a valid port number.");
            }

            return result;
        }

        private static bool TryParseCore(ReadOnlySpan<char> s, IFormatProvider? provider, out Port result)
        {
            result = default;

            var formatProvider = provider ?? CultureInfo.InvariantCulture;

            if (!ushort.TryParse(s, NumberStyles.Integer, formatProvider, out var value) ||
                value is < 1)
            {
                return false;
            }

            result = new Port(value);
            return true;
        }
    }
}