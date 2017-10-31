// -----------------------------------------------------------------------
// <copyright file="ReportingTimePeriod.cs" company="EUROSTAT">
//   Date Created : 2017-09-18
//   Copyright (c) 2012, 2017 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtil.
// 
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml;

    using Api.Exception;
    using Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using System.Globalization;

    /// <summary>
    /// This class allows to convert between Gregorian Time periods and Reporting Time Periods
    /// </summary>
    public class ReportingTimePeriod
    {
        private readonly int P3M = 3;
        private readonly int P4M = 4;
        private readonly int P6M = 6;
        private readonly int P7D = 7;
        private readonly Weekly _weekly = new Weekly();
        private readonly Regex _reportingPeriodPattern = new Regex(@"^\d{4}\-(A1|S[1-2]|T[1-3]|Q[1-4]|M(0[1-9]|1[0-2])|W(0[1-9]|[1-4][0-9]|5[0-3])|D(0[0-9][1-9]|[1-2][0-9][0-9]|3[0-5][0-9]|36[0-6]))$",RegexOptions.Compiled);
        private readonly Regex _reportingStartDatePattern = new Regex(@"^--(0[1-9]|1[0-2])-(0[1-9]|[12][0-9]|3[01])(Z|(\+|-)((0[0-9]|1[0-3]):[0-5][0-9]|14:00))?$",RegexOptions.Compiled);
        private readonly string[] _gregorianFrequencies = new[] { "Q", "T", "S", "W"};

        /// <summary>
        /// Parse two strings to a gregorian period
        /// </summary>
        /// <param name="reportingPeriod"></param>
        /// <param name="reportingYearStartDateString"></param>
        /// <returns></returns>
        public SDMXGregorianPeriod ToGregorianPeriod(string reportingPeriod, string reportingYearStartDateString)
        {
            if (string.IsNullOrWhiteSpace(reportingYearStartDateString))
            {
                reportingYearStartDateString = "--01-01";
            }

            var reportingTimePeriodValues = new ReportingTimePeriodValues(reportingPeriod, reportingYearStartDateString);
            var periodIndicator = reportingTimePeriodValues.Frequency;

            
            if (this._gregorianFrequencies.Contains(periodIndicator.FrequencyCode) && !this.CheckReportingPeriod(reportingPeriod, reportingYearStartDateString))
            {
                return new SDMXGregorianPeriod(DateUtil.FormatDate(reportingPeriod,true),periodIndicator);
            }

            if (!this._gregorianFrequencies.Contains(periodIndicator.FrequencyCode) && !this.CheckReportingPeriod(reportingPeriod,reportingYearStartDateString))
            {
                throw new SdmxSemmanticException(string.Format(CultureInfo.InvariantCulture,"reporing period composed from {0} and {1} is not valid", reportingPeriod, reportingYearStartDateString));
            }

            var reportingYearStartDate = reportingTimePeriodValues.ReportingYearStartDate;
            var reportingYearBase = reportingYearStartDate;
            var periodValue = reportingTimePeriodValues.PeriodValue;
            if (periodIndicator.FrequencyCode == this._weekly.TimeFormat.FrequencyCode)
            {
                reportingYearBase = SetDateToStartOfTheWeek(reportingYearStartDate, reportingYearStartDate.DayOfWeek);
            }

            var periodStart = DateTime.MinValue;
            var periodValueForStart = periodValue - 1;

            switch (periodIndicator.EnumType)
            {
                case TimeFormatEnumType.Year:
                    periodStart = reportingYearBase.AddYears(periodValueForStart);
                    break;
                case TimeFormatEnumType.HalfOfYear:
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P6M);
                    break;
                case TimeFormatEnumType.ThirdOfYear:
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P4M);
                    break;
                case TimeFormatEnumType.QuarterOfYear:
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P3M);
                    break;
                case TimeFormatEnumType.Month:
                    periodStart = reportingYearBase.AddMonths(periodValueForStart);
                    break;
                case TimeFormatEnumType.Week:
                    periodStart = reportingYearBase.AddDays(periodValueForStart * this.P7D);
                    break;
                case TimeFormatEnumType.Date:
                    periodStart = reportingYearBase.AddDays(periodValueForStart);
                    break;
            }

            return new SDMXGregorianPeriod(periodStart, periodIndicator) ;
        }

        /// <summary>
        /// Checks if reporting period strings are valid
        /// </summary>
        /// <param name="reportingPeriod"></param>
        /// <param name="reportingYearStartDateString"></param>
        /// <returns></returns>
        public bool CheckReportingPeriod(string reportingPeriod, string reportingYearStartDateString)
        {
            var frequency = new ReportingTimePeriodValues(reportingPeriod, reportingYearStartDateString).Frequency;
            if (frequency == null)
            {
                return false;
            }
            
            if (this._gregorianFrequencies.Contains(frequency.FrequencyCode) && string.IsNullOrWhiteSpace(reportingYearStartDateString))
            {
                return false;
            }

            if (!this._gregorianFrequencies.Contains(frequency.FrequencyCode) && string.IsNullOrWhiteSpace(reportingYearStartDateString))
            {
                return this._reportingPeriodPattern.IsMatch(reportingPeriod);
            }

            return this._reportingPeriodPattern.IsMatch(reportingPeriod) && this._reportingStartDatePattern.IsMatch(reportingYearStartDateString);
        }


        /// <summary>
        /// Convert the gregorian time to a reporting period, using as offset the specified <paramref name="reportingYearStartDate"/>
        /// </summary>
        /// <param name="sdmxDate">The SDMX date.</param>
        /// <param name="reportingYearStartDate">The reporting year start date.</param>
        /// <returns>The reporting period</returns>
        public string ToReportingPeriod(ISdmxDate sdmxDate, string reportingYearStartDate)
        {
            var frequencyCode = sdmxDate.TimeFormatOfDate.FrequencyCode;
            var dateValue = sdmxDate.Date.Value;
            int periodValue;
            var periodString = string.Empty;
            var periodStart = DateTime.MinValue;
            var utcDateTime = XmlConvert.ToDateTime(reportingYearStartDate, XmlDateTimeSerializationMode.Utc);
            var valueToAdd = dateValue.IsMonthAndDayAfter(utcDateTime)? dateValue.Year - utcDateTime.Year : dateValue.Year - utcDateTime.Year -1;
            var startDate = utcDateTime.AddYears(valueToAdd);
            switch (sdmxDate.TimeFormatOfDate.EnumType)
            {
                case TimeFormatEnumType.Year:
                    periodString = "1";
                    periodStart = startDate;
                    break;
                case TimeFormatEnumType.HalfOfYear:
                    periodValue = dateValue.MonthDifference(startDate) /this.P6M + 1;
                    periodStart= dateValue.AddMonths((-periodValue + 1)* this.P6M);
                    periodString = periodValue.ToString();
                    break;
                case TimeFormatEnumType.ThirdOfYear:
                    periodValue = dateValue.MonthDifference(startDate) / this.P4M + 1;
                    periodStart = dateValue.AddMonths((-periodValue + 1) * this.P4M);
                    periodString = periodValue.ToString();
                    break;
                case TimeFormatEnumType.QuarterOfYear:
                    periodValue = dateValue.MonthDifference(startDate) /this.P3M + 1;
                    periodStart = dateValue.AddMonths((-periodValue + 1) * this.P3M);
                    periodString = periodValue.ToString();
                    break;
                case TimeFormatEnumType.Month:
                    periodValue = dateValue.MonthDifference(startDate) + 1;
                    periodStart = dateValue.AddMonths(-periodValue+1 );
                    periodString = periodValue.ToString().PadLeft(2, '0');
                    break;
                case TimeFormatEnumType.Week:

                    startDate = SetDateToStartOfTheWeek(startDate, utcDateTime.DayOfWeek);

                    periodValue = dateValue.Subtract(startDate).Days / this.P7D + 1;
                    periodStart = dateValue.AddDays((-periodValue + 1) * this.P7D);
                    periodString = periodValue.ToString().PadLeft(2, '0');
                    break;
                case TimeFormatEnumType.Date:
                    periodValue = dateValue.Subtract(startDate).Days + 1;
                    periodStart = dateValue.AddDays(-periodValue +1);
                    periodString = periodValue.ToString().PadLeft(3, '0');
                    break;
            }

            

            return periodStart.Year + "-" + frequencyCode + periodString;
        }

        private static DateTime SetDateToStartOfTheWeek(DateTime startDate, DayOfWeek dayOfWeek)
        {
            switch (dayOfWeek)
            {
                case DayOfWeek.Friday:
                    startDate = startDate.AddDays(3);
                    break;
                case DayOfWeek.Saturday:
                    startDate = startDate.AddDays(2);
                    break;
                case DayOfWeek.Sunday:
                    startDate = startDate.AddDays(1);
                    break;
                case DayOfWeek.Tuesday:
                    startDate = startDate.AddDays(-1);
                    break;
                case DayOfWeek.Wednesday:
                    startDate = startDate.AddDays(-2);
                    break;
                case DayOfWeek.Thursday:
                    startDate = startDate.AddDays(-3);
                    break;
            }
            return startDate;
        }
    }


    public static class DateTimeExtension
    {
        public static int MonthDifference(this DateTime lValue, DateTime rValue)
        {
            return (lValue.Month - rValue.Month) + 12 * (lValue.Year - rValue.Year);
        }

        public static bool IsMonthAndDayAfter(this DateTime lValue, DateTime rValue)
        {
            if (lValue.Month > rValue.Month)
            {
                return true;
            }

            if (lValue.Month == rValue.Month)
            {
                return lValue.Day >= rValue.Day;
            }

            return false;
        }
    }
}