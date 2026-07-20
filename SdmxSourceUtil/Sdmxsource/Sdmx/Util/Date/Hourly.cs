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
using System;
using System.Globalization;

using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    ///     Daily frequency
    /// </summary>
    public class Hourly : BasePeriodicity, IPeriodicity
    {
        /// <summary>
        ///     The SDMX date format
        /// </summary>
        public const string SdmxDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

        /// <summary>
        /// The SDMX date format with offset
        /// </summary>
        public const string SdmxDateTimeFormatOffset = SdmxDateTimeFormat + "zzz";

        /// <summary>
        /// The SDMX date time format with a Z
        /// </summary>
        public const string SdmxDateTimeFormatZ = SdmxDateTimeFormat + "Z";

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
            _gesmesPeriod = new GesmesPeriod(this)
                                     {
                                         DateFormat = EdiTimeFormat.MinuteFourDigYear, 
                                         RangeFormat = EdiTimeFormat.None, 
                                         PeriodFormat = SdmxFormat, 
                                         PeriodMax = 31 // TODO
                                     };
        }

        /// <summary>
        ///     Gets when the digit starts inside a period time SDMX Time. (For SDMX TIme Period)
        ///     e.g. in Quarterly the digit x is second character "Qx" so starting from 0 it is 1
        /// </summary>
        public byte DigitStart
        {
            get
            {
                return DigitStartIndex;
            }
        }

        /// <summary>
        ///     Gets the format of the period for using it with int.ToString(string format,NumberFormatInfo)
        ///     <see cref="System.Int32" />
        ///     E.g. for monthly is "00" for quarterly is "\\Q0" (For SDMX TIme Period)
        /// </summary>
        public string Format
        {
            get
            {
                return SdmxFormat;
            }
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
        ///     Gets the number of months in a period e.g. 1 for Monthly, 3 for quarterly (For SDMX TIme Period)
        /// </summary>
        public override byte MonthsPerPeriod
        {
            get
            {
                return NumberOfMonths;
            }
        }

        /// <summary>
        ///     Gets the number of periods in a period e.g. 12 for monthly (For SDMX TIme Period)
        /// </summary>
        public short PeriodCount
        {
            get
            {
                return NumberOfPeriods;
            }
        }

        /// <summary>
        ///     Gets the period prefix if any
        /// </summary>
        public char PeriodPrefix
        {
            get
            {
                return FrequencyConstants.Null;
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
        /// <inheritdoc/>
        public override DateTimeOffset AddPeriod(DateTimeOffset dateTime)
        {
            return dateTime.AddHours(1);
        }

        /// <inheritdoc/>
        public override string AddPeriod(DateTimeOffset sdmxOffsetDateTime, int numberOfPeriods)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset
                .FromUnixTimeMilliseconds(sdmxOffsetDateTime.ToUnixTimeMilliseconds())
                .ToUniversalTime()
                .AddHours(numberOfPeriods);
            return ToString(dateTimeOffset);
        }

        /// <inheritdoc />
        public override DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            return DateTimeOffset.Parse(sdmxPeriod, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
        }

        /// <inheritdoc />
        public bool IsValidPeriod(string sdmxPeriod)
        {
            // TODO split DateTime and Hourly.
            // TODO check why we need all those instead 
            // return DateTimeOffset.TryParse(sdmxPeriod, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal,out result);
            if (sdmxPeriod == null)
            {
                throw new ArgumentNullException("sdmxPeriod");
            }

            if (sdmxPeriod.Length == 19)
            {
                // yyyy-mm-ddThh:mm:ss
                DateTimeOffset result;
                return DateTimeOffset.TryParseExact(sdmxPeriod, new string[] { "s", SdmxDateTimeFormat }, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);
            }

            if (sdmxPeriod.Length == 20 || sdmxPeriod.Length == 25)
            {
                // yyyy-mm-ddThh:mm:sszzz
                DateTimeOffset result;
                return DateTimeOffset.TryParseExact(sdmxPeriod, new string[] { "u", "o", SdmxDateTimeFormatOffset, SdmxDateTimeFormatZ }, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);
            }

            // Quick fix for accepting milliseconds TODO move to another TimeFormat
            if (sdmxPeriod.Length >= 23 && sdmxPeriod.IndexOfAny(new char[] { '/', ' ', 'P' }) == -1)
            {
                // yyyy-mm-ddThh:mm:ss.ssszzz
                DateTimeOffset result;
                return DateTimeOffset.TryParse(sdmxPeriod,  CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);
            }

            return false;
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

        /// <inheritdoc />
        public override string ToString(DateTimeOffset time)
        {
            if (time.Offset == TimeSpan.Zero)
            {
                return time.ToString(SdmxDateTimeFormat, CultureInfo.InvariantCulture);
            }

            return time.ToString(SdmxDateTimeFormatOffset, CultureInfo.InvariantCulture);
        }

        public string ToString(DateTimeOffset time, bool isStartPeriod)
        {
            return ToString(time);
        }
        string IPeriodicity.SdmxDateTimeFormat => SdmxDateTimeFormat;
    }
}