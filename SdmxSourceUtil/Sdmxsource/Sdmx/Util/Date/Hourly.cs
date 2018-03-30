// -----------------------------------------------------------------------
// <copyright file="Hourly.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     Daily frequency
    /// </summary>
    public class Hourly : BasePeriodicity, IPeriodicity
    {
        /// <summary>
        ///     The SDMX date format
        /// </summary>
        public const string SdmxDateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss";
        public const string SdmxDateTimeFormatOffset =  "yyyy'-'MM'-'dd'T'HH':'mm':'sszzz";

        /// <summary>
        ///     The SDMX just hour format
        /// </summary>
        public const string SdmxHourDateTimeFormat = "yyyy-MM-dd'T'HH";

        /// <summary>
        ///     The SDMX minutes included format
        /// </summary>
        public const string SdmxHourMinuteDateTimeFormat = "yyyy-MM-dd'T'HH:mm";

        /// <summary>
        ///     When the period digit starts
        /// </summary>
        private const byte DigitStartIndex = 0;

        /// <summary>
        ///     The number of months in a period
        /// </summary>
        private const byte NumberOfMonths = 0;

        /// <summary>
        ///     The number of months in a period
        /// </summary>
        private const short NumberOfPeriods = 8760;

        /// <summary>
        ///     The SDMX period only format
        /// </summary>
        private const string SdmxFormat = "00";

        /// <summary>
        ///     Gesmes period information
        /// </summary>
        private readonly GesmesPeriod _gesmesPeriod;

        /// <summary>
        ///     Initializes a new instance of the <see cref="Hourly" /> class.
        ///     Prevents a default instance of the <see cref="Hourly" /> class from being created.
        /// </summary>
        public Hourly()
            : base(TimeFormatEnumType.Hour)
        {
            this._gesmesPeriod = new GesmesPeriod(this)
                                     {
                                         DateFormat = EdiTimeFormat.MinuteFourDigYear, 
                                         RangeFormat = EdiTimeFormat.None, 
                                         PeriodFormat = SdmxFormat, 
                                         PeriodMax = 31 // TODO
                                     };
        }

        /// <summary>
        ///     Gets the <see cref="GesmesPeriod" />
        /// </summary>
        public GesmesPeriod Gesmes
        {
            get
            {
                return _gesmesPeriod;
            }
        }

        /// <summary>
        ///     Add period to the specified <paramref name="dateTime" /> and returns the result.
        /// </summary>
        /// <param name="dateTime">
        ///     The date time.
        /// </param>
        /// <returns>
        ///     The result of adding period to the specified <paramref name="dateTime" />
        /// </returns>
        public DateTime AddPeriod(DateTime dateTime)
        {
            return Calendar.AddHours(dateTime, 1);
        }

        /// <summary>
        ///     Convert an SDMX Time Period type to a System.DateTime object
        /// </summary>
        /// <param name="sdmxPeriod">
        ///     A string with the SDMX Time period
        /// </param>
        /// <param name="start">
        ///     Not used in this implementation
        /// </param>
        /// <returns>
        ///     A DateTime object
        /// </returns>
        public DateTime ToDateTime(string sdmxPeriod, bool start)
        {
            return DateTime.Parse(sdmxPeriod, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        /// <inheritdoc />
        public DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            return DateTimeOffset.Parse(sdmxPeriod, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
        }

        /// <summary>
        ///     Convert the specified <paramref name="time" /> to SDMX Time Period type representation
        /// </summary>
        /// <param name="time">
        ///     The <see cref="DateTime" /> object to convert
        /// </param>
        /// <param name="format">
        ///     The <see cref="string" /> time format to convert to
        /// </param>
        /// <returns>
        ///     A string with the SDMX Time Period
        /// </returns>
        public string ToString(DateTime time, string format)
        {
            switch (format)
            {
                case SdmxHourDateTimeFormat:
                case SdmxHourMinuteDateTimeFormat:
                case SdmxDateTimeFormat:
                    return time.ToString(format, CultureInfo.InvariantCulture);
                default:
                    return time.ToString(SdmxDateTimeFormat, CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        ///     Convert the specified <paramref name="time" /> to SDMX Time Period type representation
        /// </summary>
        /// <param name="time">
        ///     The <see cref="DateTime" /> object to convert
        /// </param>
        /// <returns>
        ///     A string with the SDMX Time Period
        /// </returns>
        public string ToString(DateTime time)
        {
            return time.ToString(SdmxDateTimeFormat, CultureInfo.InvariantCulture);
        }

        /// <inheritdoc />
        public string ToString(DateTimeOffset time)
        {
            return time.ToString(SdmxDateTimeFormatOffset, CultureInfo.InvariantCulture);
        }
    }
}