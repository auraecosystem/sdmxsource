// -----------------------------------------------------------------------
// <copyright file="DateUtil.cs" company="EUROSTAT">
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
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     The date util.
    /// </summary>
    public static class DateUtil
    {
        /// <summary>
        ///     The XML date pattern string.
        /// </summary>
        private const string XMLDatePatternString =
            "^[0-9][0-9][0-9][0-9]-" + "((01|03|05|07|08|10|12)-((0[1-9])|(1[0-9])|(2[0-9])|3[0-1])"
            + "|02-((0[1-9])|(1[0-9])|(2[0-9]))" + "|(04|06|09|11)-((0[1-9])|(1[0-9])|(2[0-9])|30))";

        /// <summary>
        ///     The XML hour pattern string
        /// </summary>
        private const string XMLHourPatternString = "([0-1][0-9]|2[0-3])";

        private const string XMLOffsetString = "(Z|((\\+|-)([0-1][0-9]|2[0-3]):([0-5][0-9])))?";

        /// <summary>
        ///     The XML time pattern string.
        /// </summary>
        private const string XMLTimePatternString =
            XMLHourPatternString + ":([0-5][0-9])(:[0-5][0-9])?(\\.[0-9]+)?" + XMLOffsetString;

        /// <summary>
        ///     The XML daily pattern.
        /// </summary>
        private static readonly Regex _xmlDailyPattern = new Regex(XMLDatePatternString + "$", RegexOptions.Compiled);

        /// <summary>
        ///     The XML hourly pattern.
        /// </summary>
        private static readonly Regex _xmlHourlyPattern =
            new Regex(XMLDatePatternString + "T" + XMLHourPatternString + "$", RegexOptions.Compiled);

        /// <summary>
        ///     The XML minutely pattern.
        /// </summary>
        private static readonly Regex _xmlMinutelyPattern =
            new Regex(XMLDatePatternString + "T" + XMLTimePatternString + "$", RegexOptions.Compiled);

        /// <summary>
        ///     The XML monthly pattern.
        /// </summary>
        private static readonly Regex _xmlMonthlyPattern = new Regex(
            "^[0-9][0-9][0-9][0-9]-(0[1-9]|1[0-2])$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The XML quarterly pattern.
        /// </summary>
        private static readonly Regex _xmlQuarterlyPattern = new Regex(
            "^[0-9][0-9][0-9][0-9]-Q[1-4]$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The XML semi annual pattern.
        /// </summary>
        private static readonly Regex _xmlSemiAnnualPattern = new Regex(
            "^[0-9][0-9][0-9][0-9]-B[1-2]$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The XML weekly pattern.
        /// </summary>
        private static readonly Regex _xmlWeeklyPattern = new Regex(
            "^[0-9][0-9][0-9][0-9]-W([1-9]|[1-4][0-9]|5[0-3])$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The XML yearly pattern.
        /// </summary>
        private static readonly Regex _xmlYearlyPattern = new Regex("^[0-9][0-9][0-9][0-9]$", RegexOptions.Compiled);

        private static readonly Regex _reportingYearPattern = new Regex(@"^\d{4}-A1$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex _reportingMonthRegex = new Regex(@"^\d{4}-M(0[1-9]|1[0-2])$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex _reportingDayRegex = new Regex(@"^\d{4}-D(0[0-9][1-9]|[1-2][0-9][0-9]|3[0-5][0-9]|36[0-6])$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>
        ///     Gets the date format.
        /// </summary>
        public static string DateFormat
        {
            get
            {
                return Daily.SdmxDateTimeFormat;
            }
        }

        /// <summary>
        ///     Gets a DateFormat object that can be used to format a date
        ///     string as a date object.
        ///     <p />
        ///     For a String to be successfully formatted as a Date using the
        ///     returned DateFormat object, it must conform to the ISO8601 Standard Date/Time format.
        /// </summary>
        /// <value> DateFormat object </value>
        public static string DateTimeFormat
        {
            get
            {
                // ISO8601 Standard Date/Time format
                return Hourly.SdmxDateTimeFormat;
            }
        }

        /// <summary>
        ///     Gets the date time string now.
        /// </summary>
        public static string DateTimeStringNow
        {
            get
            {
                return DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.SSS", System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        ///     Gets a DateFormat object that can be used to format a date
        ///     string as a date object. The hour only format: "yyyy-MM-dd'T'HH"
        ///     <p />
        ///     For a String to be successfully formatted as a Date using the
        ///     returned DateFormat object, it must conform to the ISO8601 Standard Date/Time format.
        /// </summary>
        /// <value> DateFormat object </value>
        public static string HourDateTimeFormat
        {
            get
            {
                // ISO8601 Standard Date/Time format
                return Hourly.SdmxHourDateTimeFormat;
            }
        }

        /// <summary>
        ///     Gets a DateFormat object that can be used to format a date
        ///     string as a date object. The hour:minute format: "yyyy-MM-dd'T'HH:mm"
        ///     <p />
        ///     For a String to be successfully formatted as a Date using the
        ///     returned DateFormat object, it must conform to the ISO8601 Standard Date/Time format.
        /// </summary>
        /// <value> DateFormat object </value>
        public static string HourMinuteDateTimeFormat
        {
            get
            {
                // ISO8601 Standard Date/Time format
                return Hourly.SdmxHourMinuteDateTimeFormat;
            }
        }

        /// <summary>
        ///     Gets the month format.
        /// </summary>
        public static string MonthFormat
        {
            get
            {
                return Monthly.SdmxDateTimeFormat;
            }
        }

        /// <summary>
        ///     Gets the year format.
        /// </summary>
        public static string YearFormat
        {
            get
            {
                return Annual.SdmxDateTimeFormat;
            }
        }

        /// <summary>
        ///     Creates a list of all the date values between the from and to dates.  The dates are iterated by the
        ///     time format.  The format of the dates is also dependant on the time format.
        /// </summary>
        /// <param name="dateFrom">
        ///     Date From
        /// </param>
        /// <param name="dateTo">
        ///     Date To
        /// </param>
        /// <param name="format">
        ///     Date Format
        /// </param>
        /// <returns>
        ///     The <see cref="IList{String}" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="format"/> is <see langword="null" />.</exception>
        public static IList<string> CreateTimeValues(DateTime dateFrom, DateTime dateTo, TimeFormat format)
        {
            if (format == null)
            {
                throw new ArgumentNullException("format");
            }

            IList<string> returnList = new List<string>();

            switch (format.EnumType)
            {
                case TimeFormatEnumType.DateTime:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, format);

                // FUNC Support iteration of date time    
                case TimeFormatEnumType.Date:
                case TimeFormatEnumType.HalfOfYear:

                case TimeFormatEnumType.Hour:

                case TimeFormatEnumType.Month:

                case TimeFormatEnumType.QuarterOfYear:

                case TimeFormatEnumType.ThirdOfYear:

                case TimeFormatEnumType.Week:

                case TimeFormatEnumType.Year:
                case TimeFormatEnumType.ReportingYear:
                case TimeFormatEnumType.ReportingMonth:
                case TimeFormatEnumType.ReportingDay:
                    IterateDateValues(dateFrom, dateTo, returnList, format.EnumType);
                    break;

                default:
                    throw new SdmxException("Unsupported time format : " + format);
            }

            return returnList;
        }

        /// <summary>
        ///     Formats a String as a date.
        ///     <p />
        ///     The expected string must be in either of the two following formats.
        ///     <ol>
        ///         <li>yyyy-MM-dd'T'HH:mm:ss.SSSz</li>
        ///         <li>yyyy-MM-dd</li>
        ///     </ol>
        /// </summary>
        /// <param name="dateObject">
        ///     Date object
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="dateObject" />
        ///     is null
        /// </exception>
        /// <returns>
        ///     The <see cref="DateTime" />
        /// </returns>
        public static DateTime FormatDate(object dateObject)
        {
            return FormatDate(dateObject, false);
        }

        /// <summary>
        ///     Formats a String as a date.
        ///     <p />
        ///     The expected string must be in either of the two following formats.
        ///     <ol>
        ///         <li>yyyy-MM-dd'T'HH:mm:ss.SSSz</li>
        ///         <li>yyyy-MM-dd</li>
        ///     </ol>
        /// </summary>
        /// <param name="dateObject">
        ///     Date object
        /// </param>
        /// <param name="startOfPeriod">
        ///     The start Of Period.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="dateObject" />
        ///     is null
        /// </exception>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        public static DateTime FormatDate(object dateObject, bool startOfPeriod)
        {
            if (dateObject == null)
            {
                throw new ArgumentNullException("dateObject");
            }

            if (dateObject is DateTime)
            {
                return (DateTime)dateObject;
            }

            if (dateObject is DateTimeOffset)
            {
                return ((DateTimeOffset)dateObject).UtcDateTime;
            }

            var dateString = dateObject as string;

            if (dateString == null)
            {
                throw new ArgumentException("Date type not recognised : " + dateObject.GetType().FullName);
            }

            if (dateString.Length == 0)
            {
                return DateTime.MinValue;
            }

            return FormatDate(dateString, startOfPeriod);
        }

        /// <summary>
        ///     Formats a String as a date.
        ///     <p />
        ///     The expected string must be in either of the two following formats.
        ///     <ol>
        ///         <li>yyyy-MM-dd'T'HH:mm:ss.SSSz</li>
        ///         <li>yyyy-MM-dd</li>
        ///     </ol>
        /// </summary>
        /// <param name="dateObject">
        ///     Date object
        /// </param>
        /// <param name="startOfPeriod">
        ///     The start Of Period.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="dateObject" />
        ///     is null
        /// </exception>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        public static DateTimeOffset FormatDateWithOffSet(object dateObject, bool startOfPeriod)
        {
            if (dateObject == null)
            {
                throw new ArgumentNullException("dateObject");
            }

            if (dateObject is DateTime)
            {
                return new DateTimeOffset((DateTime)dateObject);
            }

            if (dateObject is DateTimeOffset)
            {
                return (DateTimeOffset)dateObject;
            }

            var dateString = dateObject as string;

            if (dateString == null)
            {
                throw new ArgumentException("Date type not recognised : " + dateObject.GetType().FullName);
            }

            if (dateString.Length == 0)
            {
                return DateTime.MinValue;
            }

            return FormatDateOffSet(dateString, startOfPeriod);
        }

        /// <summary>
        ///     The format date.
        /// </summary>
        /// <param name="dt">
        ///     The dt.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string FormatDate(DateTime dt)
        {
            return dt.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        ///     The format date.
        /// </summary>
        /// <param name="dt">
        ///     The dt.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string FormatDate(DateTimeOffset dt)
        {
            return dt.ToString(Hourly.SdmxDateTimeFormatOffset, CultureInfo.InvariantCulture);
        }

        /// <summary>
        ///     Return an SDMX-ML formatted time period, based on the frequency supplied. The value
        ///     returned from this method will be determined based on the frequency and the date value
        ///     supplied as follows:
        ///     Annual: The year of the date
        ///     Biannual: January 1 - June 30 = 1st half, July 1 - December 31 = 2nd half
        ///     Triannual: January 1 - April 30 = 1st third, May 1 - August 30 = 2nd third, September 1 - December 31 = 3rd third
        ///     Quarterly: January 1 - March 31 = 1st quarter, April 1 - June 30 = 2nd quarter, July 1 - September 30 = 3rd
        ///     quarter, October 1 - December 31 = 4th quarter
        ///     Mothly: The month of the date
        ///     Weekly: The week of the year according to ISO 8601.
        ///     Daily: The date only
        ///     Hourly: The full date time representation.
        /// </summary>
        /// <param name="date">
        ///     the date to convert
        /// </param>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <returns>
        ///     The date in SDMX-ML <c>TimePeriodType</c> format.
        /// </returns>
        public static string FormatDate(DateTime date, TimeFormatEnumType format)
        {
            IPeriodicity periodicity = PeriodicityFactory.Create(format);
            return periodicity.ToString(date);
        }

        /// <summary>
        /// Return an SDMX-ML formatted time period, based on the time format supplied.
        /// </summary>
        /// <param name="dateOffsetDuration">Duration of the date offset.</param>
        /// <param name="timeFormat">The time format.</param>
        /// <returns>The date in SDMX-ML <c>TimePeriodType</c> format.</returns>
        public static string FormatDate(DateTimeOffsetDuration dateOffsetDuration, TimeFormat timeFormat)
        {
            IPeriodicity periodicity = PeriodicityFactory.Create(timeFormat);
            return periodicity.ToString(dateOffsetDuration);
        }

        /// <summary>
        ///   Return an SDMX-ML formatted time period, based on the duration supplied.
        /// </summary>
        /// <param name="dateOffsetDuration">Duration of the date offset.</param>
        /// <returns>
        ///     The date in SDMX-ML <c>TimePeriodType</c> format.
        /// </returns>
        public static string FormatDate(DateTimeOffsetDuration dateOffsetDuration)
        {
            var isoDuration = dateOffsetDuration.Duration.ToString();
            var timeFormat = TimeFormat.Values.FirstOrDefault(x => isoDuration.Equals(x.IsoDuration));
            if (timeFormat == null)
            {
                timeFormat = TimeFormat.TimeRange;
            }

            return FormatDate(dateOffsetDuration, timeFormat);
        }

        /// <summary>
        ///     Return an SDMX-ML formatted time period, based on the frequency supplied. The value
        ///     returned from this method will be determined based on the frequency and the date value
        ///     supplied as follows:
        ///     Annual: The year of the date
        ///     Biannual: January 1 - June 30 = 1st half, July 1 - December 31 = 2nd half
        ///     Triannual: January 1 - April 30 = 1st third, May 1 - August 30 = 2nd third, September 1 - December 31 = 3rd third
        ///     Quarterly: January 1 - March 31 = 1st quarter, April 1 - June 30 = 2nd quarter, July 1 - September 30 = 3rd
        ///     quarter, October 1 - December 31 = 4th quarter
        ///     Mothly: The month of the date
        ///     Weekly: The week of the year according to ISO 8601.
        ///     Daily: The date only
        ///     Hourly: The full date time representation.
        /// </summary>
        /// <param name="date">
        ///     the date to convert
        /// </param>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <returns>
        ///     The date in SDMX-ML <c>TimePeriodType</c> format.
        /// </returns>
        public static string FormatDate(DateTimeOffset date, TimeFormatEnumType format)
        {
            IPeriodicity periodicity = PeriodicityFactory.Create(format);
            return periodicity.ToString(date);
        }
        /// <summary>
        /// Formats a SDMX Period as <see cref="DateTimeOffsetDuration" />.
        /// </summary>
        /// <param name="sdmxPeriod">The SDMX period.</param>
        /// <returns>The <see cref="DateTimeOffsetDuration" />.</returns>
        public static DateTimeOffsetDuration FormatDateOffSetDuration(string sdmxPeriod)
        {
            TimeFormat timeFormat = GetTimeFormatOfDate(sdmxPeriod);
            return PeriodicityFactory.Create(timeFormat.EnumType).ToDateTimeOffsetDuration(sdmxPeriod);
        }

        /// <summary>
        /// Normalizes the time range.
        /// </summary>
        /// <param name="endTime">The end time.</param>
        /// <param name="duration">The duration.</param>
        /// <returns>Org.Sdmxsource.Sdmx.Util.Date.DateTimeOffsetDuration.</returns>
        public static DateTimeOffsetDuration NormalizeTimeRange(DateTimeOffset endTime, TimeDuration duration)
        {
            var startDate = endTime
                .AddYears(-duration.Years)
                .AddMonths(-duration.Months)
                .AddDays(-duration.Days)
                .AddHours(-duration.Hours)
                .AddMinutes(-duration.Minutes)
                .AddSeconds(-duration.Seconds)
                .AddMilliseconds(-duration.Milliseconds);
            return new DateTimeOffsetDuration(startDate, duration);
        }

        public static DateTimeOffsetDuration NormalizeTimeRange(DateTimeOffset startDate, DateTimeOffset endTime)
        {
            var diff = endTime - startDate;
            return new DateTimeOffsetDuration(startDate, new TimeDuration(0, 0, diff));
        }

        public static DateTimeOffsetDuration NormalizeTimeRange(string timeRange)
        {
            if (string.IsNullOrWhiteSpace(timeRange))
            {
                throw new ArgumentException("This cannot be null or empty", nameof(timeRange));
            }

            var index = timeRange.IndexOf('/');
            if (index == -1)
            {
                throw new SdmxSemmanticException("Provided time range doesn't appear to be valid. There is no '/'");
            }

            IPeriodicity timeRangePeriodicity = PeriodicityFactory.Create(TimeFormat.TimeRange);
            if (timeRangePeriodicity.IsValidPeriod(timeRange))
            {
                return timeRangePeriodicity.ToDateTimeOffsetDuration(timeRange);
            }
            
            // We check for either Pduration/endDate or startDate/endDate
            var dateTime = PeriodicityFactory.Create(TimeFormat.DateTime);

            var endDateVal = timeRange.Substring(index + 1);
            var endDate = dateTime.ToDateTimeOffSet(endDateVal, false);
            if (timeRange[0] == 'P')
            {
                var isoDuration = timeRange.Substring(0, index);
                var duration = TimeDuration.Parse(isoDuration);
                return NormalizeTimeRange(endDate, duration);
            }

            var startDate = timeRange.Substring(0, index);

        }

        /// <summary>
        ///     Gets the date formatter.
        /// </summary>
        /// <param name="pattern">The pattern.</param>
        /// <returns>The date format.</returns>
        /// <remarks>
        ///     Note the <see cref="DateFormat" /> is a very simple port from JDK DateFormat because no such class exists in
        ///     .NET framework. It only supports Parse and Format.
        /// </remarks>
        public static DateFormat GetDateFormatter(string pattern)
        {
            return new DateFormat(pattern);
        }

        /// <summary>
        ///     Validates the date is in SDMX date/time format, and returns the Time Format for the date
        /// </summary>
        /// <param name="dateStr">
        ///     Date string
        /// </param>
        /// <returns>
        ///     The <see cref="TimeFormat" />.
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     if the data format is invalid, with regards to the allowed SDMX date formats
        /// </exception>
        public static TimeFormat GetTimeFormatOfDate(string dateStr)
        {
            if (dateStr == null)
            {
                throw new ArgumentException("Could not determine date format, date null");
            }

            if (dateStr.Length < 4)
            {
                throw new SdmxSemmanticException(ExceptionCode.InvalidDateFormat, dateStr);
            }

            foreach (var timeFormat in TimeFormat.Values)
            {
                if (PeriodicityFactory.Create(timeFormat).IsValidPeriod(dateStr))
                {
                    return timeFormat;
                }
            }

            throw new SdmxSemmanticException(ExceptionCode.InvalidDateFormat, dateStr);
        }

        /// <summary>
        ///     Moves to end of the specified period.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="timeFormat">The time format.</param>
        /// <returns>the date at the end</returns>
        public static DateTime MoveToEndofPeriod(DateTime date, TimeFormat timeFormat)
        {
            string dateAsString = FormatDate(date, timeFormat);
            return FormatDateEndPeriod(dateAsString);
        }

        /// <summary>
        ///     The week format.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string WeekFormat()
        {
            return Weekly.SdmxDateTimeFormat;
        }

        /// <summary>
        ///     The format date.
        /// </summary>
        /// <param name="valueRen">
        ///     The value ren.
        /// </param>
        /// <param name="startOfPeriod">
        ///     The start of period.
        /// </param>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        private static DateTime FormatDate(string valueRen, bool startOfPeriod)
        {
            TimeFormat timeFormat = GetTimeFormatOfDate(valueRen);
            return PeriodicityFactory.Create(timeFormat.EnumType).ToDateTime(valueRen, startOfPeriod);
        }

        /// <summary>
        ///     The format date.
        /// </summary>
        /// <param name="valueRen">
        ///     The value ren.
        /// </param>
        /// <param name="startOfPeriod">
        ///     The start of period.
        /// </param>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        private static DateTimeOffset FormatDateOffSet(string valueRen, bool startOfPeriod)
        {
            TimeFormat timeFormat = GetTimeFormatOfDate(valueRen);
            return PeriodicityFactory.Create(timeFormat.EnumType).ToDateTimeOffSet(valueRen, startOfPeriod);
        }

        /// <summary>
        ///     Formats the date end period.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The end period</returns>
        private static DateTime FormatDateEndPeriod(string value)
        {
            TimeFormat timeFormat = GetTimeFormatOfDate(value);
            IPeriodicity periodicity = PeriodicityFactory.Create(timeFormat);
            return periodicity.ToDateTime(value, false);
        }

        /// <summary>
        ///     The iterate date values.
        /// </summary>
        /// <param name="dateFrom">
        ///     The date from.
        /// </param>
        /// <param name="dateTo">
        ///     The date to.
        /// </param>
        /// <param name="returnList">
        ///     The return list.
        /// </param>
        /// <param name="format">
        ///     The format.
        /// </param>
        private static void IterateDateValues(
            DateTime dateFrom, 
            DateTime dateTo, 
            ICollection<string> returnList, 
            TimeFormatEnumType format)
        {
            IPeriodicity periodicity = PeriodicityFactory.Create(format);

            DateTime pointer = dateFrom;
            while ((pointer.Ticks / 10000) <= (dateTo.Ticks / 10000))
            {
                returnList.Add(FormatDate(pointer, format));
                pointer = periodicity.AddPeriod(pointer);
            }
        }
    }
}