// -----------------------------------------------------------------------
// <copyright file="ReportingMonthly.cs" company="EUROSTAT">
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
    ///     Monthly Frequency
    /// </summary>
    public class ReportingMonthly : BasePeriodicity, IPeriodicity
    {
        /// <summary>
        ///     The SDMX date format
        /// </summary>
        public const string SdmxDateTimeFormat = "yyyy'-M'MM";

        /// <summary>
        ///     The SDMX date format (with offset) To use only for parsing
        /// </summary>
        public const string SdmxDateTimeFormatWithOffset = "yyyy'-M'MMzzz";

        /// <summary>
        ///     When the period digit starts
        /// </summary>
        private const byte DigitStartIndex = 1;

        /// <summary>
        ///     The number of months in a period
        /// </summary>
        private const byte NumberOfMonths = 1;

        /// <summary>
        ///     The number of months in a period
        /// </summary>
        private const short NumberOfPeriods = 12;

        /// <summary>
        ///     The SDMX period only format
        /// </summary>
        private const string SdmxFormat = "\\M00";

        /// <summary>
        ///     Gesmes period information
        /// </summary>
        private readonly GesmesPeriod _gesmesPeriod;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportingMonthly"/> class. 
        /// </summary>
        public ReportingMonthly()
            : base(TimeFormatEnumType.ReportingMonth)
        {
            _gesmesPeriod = new GesmesPeriod(this)
                                     {
                                         DateFormat = EdiTimeFormat.Month, 
                                         RangeFormat = EdiTimeFormat.RangeMonthly, 
                                         PeriodFormat = SdmxFormat, 
                                         PeriodMax = NumberOfPeriods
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
                return FrequencyConstants.ReportingMonth;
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
            return Calendar.AddMonths(dateTime, NumberOfMonths);
        }

        /// <inheritdoc />
        public override DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            return PeriodicityHelper.ConvertGregorianToDateTime(sdmxPeriod, SdmxDateTimeFormat, SdmxDateTimeFormatWithOffset);
        }

        /// <inheritdoc />
        public override DateTimeOffset EnsureBeginingOfPeriod(DateTimeOffset startPeriod)
        {
            return EnsureBeginingOfMonth(startPeriod, 1);
        }

        /// <inheritdoc />
        public bool IsValidPeriod(string sdmxPeriod)
        {
            if (sdmxPeriod == null)
            {
                throw new ArgumentNullException("sdmxPeriod");
            }

            if (sdmxPeriod.Length == 8)
            {
                // yyyy-Mmm
                DateTimeOffset result;
                return DateTimeOffset.TryParseExact(sdmxPeriod, SdmxDateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);
            }

            if (sdmxPeriod.Length == 9 || sdmxPeriod.Length == 14)
            {
                // yyyy-Mmmzzz
                DateTimeOffset result;
                return DateTimeOffset.TryParseExact(sdmxPeriod, SdmxDateTimeFormatWithOffset, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);
            }

            return false;
        }

        /// <inheritdoc />
        public override string ToString(DateTimeOffset time)
        {
            time = EnsureBeginingOfMonth(time, 1);
            // Try to maintain compatibility, do not add 'Z'
            if (time.Offset == TimeSpan.Zero)
            {
                return time.ToString(SdmxDateTimeFormat, CultureInfo.InvariantCulture);
            }

            return time.ToString(SdmxDateTimeFormatWithOffset, CultureInfo.InvariantCulture);
        }

        public string ToString(DateTimeOffset time, bool isStartPeriod)
        {
            if (isStartPeriod)
            {
                return ToString(time);
            }

            if (time.Offset == TimeSpan.Zero)
            {
                return time.ToString(SdmxDateTimeFormat, CultureInfo.InvariantCulture);
            }

            return time.ToString(SdmxDateTimeFormatWithOffset, CultureInfo.InvariantCulture);
        }

        string IPeriodicity.SdmxDateTimeFormat => SdmxDateTimeFormat;
    }
}