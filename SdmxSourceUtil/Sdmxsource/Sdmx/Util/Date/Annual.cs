// -----------------------------------------------------------------------
// <copyright file="Annual.cs" company="EUROSTAT">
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
using System.Linq;

using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    ///     The annual.
    /// </summary>
    public class Annual : BasePeriodicity, IPeriodicity
    {
        /// <summary>
        ///     The SDMX date format
        /// </summary>
        public const string SdmxDateTimeFormat = "yyyy";

        /// <summary>
        ///     The SDMX date format with offset
        /// </summary>
        public const string SdmxDateTimeFormatWithOffSet = "yyyyzzz";

        /// <summary>
        ///     When the period digit starts
        /// </summary>
        private const byte DigitStartIndex = 0;

        /// <summary>
        ///     The number of months in a period
        /// </summary>
        private const byte NumberOfMonths = 12;

        /// <summary>
        ///     The number of periods
        /// </summary>
        private const short NumberOfPeriods = 0;

        /// <summary>
        /// The format size.
        /// </summary>
        private const int FormatSize = 4;

        /// <summary>
        ///     Gesmes period information
        /// </summary>
        private readonly GesmesPeriod _gesmesPeriod;

        /// <summary>
        /// Ensure we work with InvariantCulture
        /// </summary>

        /// <summary>
        ///     Initializes a new instance of the <see cref="Annual" /> class.
        /// </summary>
        public Annual()
            : base(TimeFormatEnumType.Year)
        {
            _gesmesPeriod = new GesmesPeriod(this)
                                     {
                                         DateFormat = EdiTimeFormat.Year, 
                                         RangeFormat = EdiTimeFormat.RangeYear, 
                                         PeriodFormat = string.Empty, 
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
        ///     Gets the format of the period for using it with int.ToString(string format,NumberFormatInfo)
        ///     <see cref="System.Int32" />
        ///     E.g. for monthly is "00" for quarterly is "\\Q0" (For SDMX TIme Period)
        /// </summary>
        public string Format
        {
            get
            {
                return string.Empty;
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
            return Calendar.AddYears(dateTime, 1);
        }
        /// <inheritdoc/>
        public override DateTimeOffset AddPeriod(DateTimeOffset dateTime)
        {
            return dateTime.AddYears(1);
        }

        /// <inheritdoc/>
        public override string AddPeriod(DateTimeOffset dateTimeOffset, int numberOfPeriods)
        {
            DateTimeOffset offsetDateTime = dateTimeOffset.AddYears(numberOfPeriods);

            return ToString(offsetDateTime); //offsetDateTime.ToString("yyyy-MM-ddTHH:mm:sszzz");
        }

        /// <summary>
        ///     Convert an SDMX Time Period type to a System.DateTime object
        /// </summary>
        /// <param name="sdmxPeriod">
        ///     A string with the SDMX Time period
        /// </param>
        /// <param name="start">
        ///     If it is true it will expand to the start of the period else towards the end e.g. if it is true 2001-04 will become
        ///     2001-04-01 else it will become 2001-04-30
        /// </param>
        /// <returns>
        ///     A DateTime object
        /// </returns>
        public override DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            int defDay = 1;
            int defMonth = 1;
            int defHour = 0;
            int defMinSec = 0;
            if (!start)
            {
                defDay = 31;
                defMonth = 12;
                defHour = 23;
                defMinSec = 59;
            }

            if (!string.IsNullOrEmpty(sdmxPeriod))
            {
                TimeSpan offset = TimeSpan.Zero; 
                if (sdmxPeriod.Length > FormatSize)
                {
                    offset = PeriodicityHelper.GetTimeSpan(sdmxPeriod, FormatSize);

                    sdmxPeriod = sdmxPeriod.Substring(0, FormatSize);
                }

                string[] dateFields = sdmxPeriod.Split(new[] { '-' }, 3);
                if (dateFields.Length == 1)
                {
                    return new DateTimeOffset(
                        Convert.ToInt32(dateFields[0].Substring(0, 4), CultureInfo.InvariantCulture),
                        defMonth,
                        defDay,
                        defHour,
                        defMinSec,
                        defMinSec,
                        offset);
                }
            }

            return PeriodicityHelper.GetDefaultValue();
        }

        /// <inheritdoc />
        public bool IsValidPeriod(string sdmxPeriod)
        {
            if (sdmxPeriod == null)
            {
                throw new ArgumentNullException("sdmxPeriod");
            }

            if (sdmxPeriod.Length != 4)
            {
                return false;
            }

            return sdmxPeriod.All(char.IsNumber);
        }

        /// <inheritdoc/>
        public override DateTimeOffset EnsureBeginingOfPeriod(DateTimeOffset startPeriod)
        {
            return EnsureIncludesWholeYear(startPeriod);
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
        public override string ToString(DateTimeOffset time)
        {
            IFormatProvider fmt = CultureInfo.InvariantCulture;
            time = EnsureIncludesWholeYear(time);
            string format = time.Offset == TimeSpan.Zero ? SdmxDateTimeFormat : SdmxDateTimeFormatWithOffSet;
            return time.ToString(format, fmt);
        }

        public string ToString(DateTimeOffset time, bool isStrart)
        {
            if (isStrart)
            {
               return ToString(time);
            }

            IFormatProvider fmt = CultureInfo.InvariantCulture;          
            string format = time.Offset == TimeSpan.Zero ? SdmxDateTimeFormat : SdmxDateTimeFormatWithOffSet;
            return time.ToString(format, fmt);
        }

        string IPeriodicity.SdmxDateTimeFormat => SdmxDateTimeFormat;
    }

}