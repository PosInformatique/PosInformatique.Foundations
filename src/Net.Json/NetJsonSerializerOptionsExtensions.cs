//-----------------------------------------------------------------------
// <copyright file="NetJsonSerializerOptionsExtensions.cs" company="P.O.S Informatique">
//     Copyright (c) P.O.S Informatique. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Text.Json
{
    using PosInformatique.Foundations.Net.Json;

    /// <summary>
    /// Contains extension methods to configure <see cref="JsonSerializerOptions"/>.
    /// </summary>
    public static class NetJsonSerializerOptionsExtensions
    {
        /// <summary>
        /// Registers the <see cref="IPAddressJsonConverter"/> to the <paramref name="options"/>.
        /// </summary>
        /// <param name="options">The options to configure.</param>
        /// <returns>The <paramref name="options"/> instance to continue the configuration.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="options"/> is <see langword="null"/>.</exception>
        public static JsonSerializerOptions AddNetConverters(this JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (!options.Converters.Any(c => c is IPAddressJsonConverter))
            {
                options.Converters.Add(new IPAddressJsonConverter());
            }

            return options;
        }
    }
}