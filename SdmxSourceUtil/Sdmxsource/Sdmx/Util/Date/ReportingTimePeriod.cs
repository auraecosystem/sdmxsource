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

    /// <summary>
    /// ReportingTimePeriod
    /// </summary>
    public class ReportingTimePeriod
    {
        private readonly int P3M = 3;
        private readonly int P4M = 4;
        private readonly int P6M = 6;
        private readonly int P7D = 7;

        /// <summary>
        /// Parse two strings to a gregorian period
        /// </summary>
        /// <param name="reportingPeriod"></param>
        /// <param name="reportingYearStartDateString"></param>
        /// <returns></returns>
        public Tuple<DateTime, DateTime> Parse(string reportingPeriod, string reportingYearStartDateString)
        {
            var weekly = new Weekly();
            var reportingTimePeriodValues = new ReportingTimePeriodValues(reportingPeriod, reportingYearStartDateString);
            var reportingYearStartDate = reportingTimePeriodValues.ReportingYearStartDate;
            var reportingYearBase = reportingYearStartDate;
            var periodIndicator = DateUtil.GetTimeFormatOfDate(reportingPeriod).FrequencyCode;
            var periodValue = reportingTimePeriodValues.PeriodValue;
            if (periodIndicator == weekly.TimeFormat.FrequencyCode)
            {
                switch (reportingYearStartDate.DayOfWeek)
                {
                    case DayOfWeek.Friday:
                        reportingYearBase = reportingYearStartDate.AddDays(3);
                        break;
                    case DayOfWeek.Saturday:
                        reportingYearBase = reportingYearStartDate.AddDays(2);
                        break;
                    case DayOfWeek.Sunday:
                        reportingYearBase = reportingYearStartDate.AddDays(1);
                        break;
                    case DayOfWeek.Tuesday:
                        reportingYearBase = reportingYearStartDate.AddDays(-1);
                        break;
                    case DayOfWeek.Wednesday:
                        reportingYearBase = reportingYearStartDate.AddDays(-2);
                        break;
                    case DayOfWeek.Thursday:
                        reportingYearBase = reportingYearStartDate.AddDays(-3);
                        break;
                }
            }

            var periodStart = DateTime.MinValue;
            var periodEnd = DateTime.MaxValue;
            var periodValueForStart = (periodValue - 1);
            switch (periodIndicator)
            {
                case "A":
                    periodStart = reportingYearBase.AddYears(periodValueForStart);
                    periodEnd = reportingYearBase.AddYears(periodValue);
                    break;
                case "S":
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P6M);
                    periodEnd = reportingYearBase.AddMonths(periodValue * this.P6M);
                    break;
                case "T":
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P4M);
                    periodEnd = reportingYearBase.AddMonths(periodValue * this.P4M);
                    break;
                case "Q":
                    periodStart = reportingYearBase.AddMonths(periodValueForStart * this.P3M);
                    periodEnd = reportingYearBase.AddMonths(periodValue * this.P3M);
                    break;
                case "M":
                    periodStart = reportingYearBase.AddMonths(periodValueForStart - 1);
                    periodEnd = reportingYearBase.AddMonths(periodValue);
                    break;
                case "W":
                    periodStart = reportingYearBase.AddDays(periodValueForStart * this.P7D);
                    periodEnd = reportingYearBase.AddDays(periodValue * this.P7D);
                    break;
                case "D":
                    periodStart = reportingYearBase.AddDays(periodValueForStart);
                    periodEnd = reportingYearBase.AddDays(periodValue);
                    break;
            }

            periodEnd = periodEnd.Subtract(TimeSpan.FromSeconds(1));
            return new Tuple<DateTime, DateTime>(periodStart, periodEnd);
        }
    }
}