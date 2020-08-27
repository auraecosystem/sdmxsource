// -----------------------------------------------------------------------
// <copyright file="RangeScope.cs" company="EUROSTAT">
//   Date Created : 2018-03-29
//   Copyright (c) 2009, 2018 by the European Commission, represented by Eurostat.   All rights reserved.
// 
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// 
// https://joinup.ec.europa.eu/software/page/eupl 
// 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Globalization;
using System.Net;
using System.Net.Mime;

namespace Org.Sdmxsource.Util
{
    /// <inheritdoc />
    /// <summary>
    /// RangeScope
    /// </summary>
    /// <seealso cref="T:System.IDisposable" />
    public class HeaderScope : IDisposable
    {
        [ThreadStatic]
        private static int _numberOfStructureRecords;

        [ThreadStatic]
        private static Tuple<long?, long?> _range;

        [ThreadStatic]
        private static bool _isPit;

        [ThreadStatic]
        private static DateTime _dataLastUpdate;

        [ThreadStatic] private static bool _writeUrn;

        /// <summary>
        /// Initializes a new instance of the <see cref="HeaderScope" /> class.
        /// </summary>
        /// <param name="headerCollection">The header collection.</param>
        /// <param name="writeUrn">if set to <c>true</c> [write urn].</param>
        public HeaderScope(WebHeaderCollection headerCollection, bool writeUrn)
        {
            var header = headerCollection[HttpRequestHeader.Range];
            if (header != null)
            {
                _range = ParseHeaderString(header);
            }

            var releaseHeader = headerCollection["X-Release"];
            if (!string.IsNullOrEmpty(releaseHeader) && releaseHeader.Equals("PIT", StringComparison.OrdinalIgnoreCase))
            {
                _isPit = true;
            }

            _writeUrn = writeUrn;
        }


        /// <summary>
        /// Gets or sets a value indicating whether [write urn].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [write urn]; otherwise, <c>false</c>.
        /// </value>
        public static bool WriteUrn
        {
            get => _writeUrn;
            set => _writeUrn = value;
        }

        /// <summary>
        /// Gets the number of structure records.
        /// </summary>
        /// <value>
        /// The number of structure records.
        /// </value>
        public static int NumberOfStructureRecords
        {
            get => _numberOfStructureRecords;
            set => _numberOfStructureRecords = value;
        }

        /// <summary>
        /// Gets the range.
        /// </summary>
        /// <value>
        /// The range.
        /// </value>
        public static Tuple<long?, long?> Range => _range;

        /// <summary>Gets or sets a value indicating whether it is a point in time query.</summary>
        /// <value>
        ///   <c>true</c> if [point in time]; otherwise, <c>false</c>.
        /// </value>
        public static bool IsPit => _isPit;

        /// <summary>
        /// Gets or sets the data last update.
        /// </summary>
        /// <value>
        /// The data last update.
        /// </value>
        public static DateTime DataLastUpdate
        {
            get { return _dataLastUpdate; }
            set { _dataLastUpdate = value; }
        }

        /// <summary>
        /// Gets the unit.
        /// </summary>
        /// <value>
        /// The unit.
        /// </value>
        public static string Unit => "values";

        /// <summary>
        /// Parses the header string.
        /// </summary>
        /// <param name="header">The header.</param>
        /// <returns></returns>
        public static Tuple<long?, long?> ParseHeaderString(string header)
        {
            var index = header.Replace(" ", string.Empty).IndexOf(Unit + "=", StringComparison.Ordinal);
            if (index == -1)
            {
                // values= not found
                return null;
            }

            var ranges = header.Replace(Unit + "=", "").Split(',');
            if (ranges.Length != 1)
            {
                // we don't support multiple ranges
                return null;
            }

            var range = ranges[0].Split('-');
            if (range.Length > 2 || range.Length < 1)
            {
                // invalid range specification
                return null;
            }

            long lowerLimit;
            if (!long.TryParse(range[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out lowerLimit))
            {
                // ignore range
                return null;
            }

            long upperLimit;
            if (range.Length < 2 || !long.TryParse(range[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out upperLimit))
            {
                // upper limit is optional
                return new Tuple<long?, long?>(lowerLimit, null);
            }

            if (lowerLimit > upperLimit)
            {
                return null;
            }

            return new Tuple<long?, long?>(lowerLimit, upperLimit);
        }

        /// <inheritdoc />
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _range = null;
            }
        }
    }
}