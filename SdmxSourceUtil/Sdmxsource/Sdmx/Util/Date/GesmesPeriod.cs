// -----------------------------------------------------------------------
// <copyright file="GesmesPeriod.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     This class contains information related to a GESMES/TS periodicity
    /// </summary>
    public class GesmesPeriod
    {
        /// <summary>
        ///     The periodicity
        /// </summary>
        private readonly IPeriodicity _periodicity;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GesmesPeriod" /> class.
        /// </summary>
        /// <param name="periodicity">The periodicity.</param>
        public GesmesPeriod(IPeriodicity periodicity)
        {
            this._periodicity = periodicity;
        }

        /// <summary>
        ///     Gets or sets the single period time format code
        /// </summary>
        public EdiTimeFormat DateFormat { get; set; }

        /// <summary>
        ///     Gets or sets the period number format
        /// </summary>
        public string PeriodFormat { get; set; }

        /// <summary>
        ///     Gets or sets the maximum value of a period
        /// </summary>
        public int PeriodMax { get; set; }

        /// <summary>
        ///     Gets or sets the extra modifiers that should be XOR'ed with <see cref="DateFormat" /> for the
        ///     <see
        ///         cref="RangeTimeFormat" />
        /// </summary>
        public EdiTimeFormat RangeFormat { get; set; }

        /// <summary>
        ///     Gets the range period time format code
        /// </summary>
        public int RangeTimeFormat
        {
            get
            {
                return (int)this.RangeFormat;
            }
        }

        /// <summary>
        ///     Gets the SDMX time format.
        /// </summary>
        /// <value>
        ///     The SDMX time format.
        /// </value>
        public TimeFormat SdmxTimeFormat
        {
            get
            {
                return this._periodicity.TimeFormat;
            }
        }

        /// <summary>
        ///     Gets the difference between <paramref name="first" /> and <paramref name="second" />
        /// </summary>
        /// <param name="first">
        ///     The first value
        /// </param>
        /// <param name="second">
        ///     The second value
        /// </param>
        /// <returns>
        ///     the difference between <paramref name="first" /> and <paramref name="second" />
        /// </returns>
        public int Diff(int first, int second)
        {
            if (string.IsNullOrEmpty(this.PeriodFormat))
            {
                return first - second;
            }

            int firstYear;
            int firstPeriod;
            int secondYear;
            int secondPeriod;
            if (first > 99999)
            {
                firstYear = first / 100;
                firstPeriod = first % 100;
            }
            else
            {
                firstYear = first / 10;
                firstPeriod = first % 10;
            }

            if (second > 99999)
            {
                secondYear = second / 100;
                secondPeriod = second % 100;
            }
            else
            {
                secondYear = second / 10;
                secondPeriod = second % 10;
            }

            return ((firstYear - secondYear) * this.PeriodMax) + (firstPeriod - secondPeriod);
        }
    }
}