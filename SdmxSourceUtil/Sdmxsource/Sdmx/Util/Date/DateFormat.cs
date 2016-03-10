// -----------------------------------------------------------------------
// <copyright file="DateFormat.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     The date format.
    /// </summary>
    /// <remarks>
    ///     Note the <see cref="DateFormat" /> is a very simple port from JDK DateFormat because no such class exists in
    ///     .NET framework. It only supports Parse and Format.
    /// </remarks>
    public class DateFormat
    {
        /// <summary>
        ///     The _format string.
        /// </summary>
        private readonly string _formatString;

        /// <summary>
        ///     The _invariant culture.
        /// </summary>
        private readonly CultureInfo _invariantCulture;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DateFormat" /> class.
        /// </summary>
        /// <param name="formatString">
        ///     The format string.
        /// </param>
        public DateFormat(string formatString)
        {
            this._invariantCulture = CultureInfo.InvariantCulture;
            this._formatString = formatString;
        }

        /// <summary>
        ///     Formats the specified input.
        /// </summary>
        /// <param name="input">
        ///     The input.
        /// </param>
        /// <returns>
        ///     The specified <see cref="DateTime" /> as text.
        /// </returns>
        public string Format(DateTime input)
        {
            return input.ToString(this._formatString, this._invariantCulture);
        }

        /// <summary>
        ///     Parses the specified input.
        /// </summary>
        /// <param name="input">
        ///     The input.
        /// </param>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        public DateTime Parse(string input)
        {
            return DateTime.ParseExact(
                input, 
                this._formatString, 
                this._invariantCulture, 
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AllowWhiteSpaces);
        }
    }
}