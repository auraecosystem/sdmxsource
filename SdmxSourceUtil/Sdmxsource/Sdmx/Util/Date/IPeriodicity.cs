// -----------------------------------------------------------------------
// <copyright file="IPeriodicity.cs" company="EUROSTAT">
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

using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    ///     Interface for various frequencies
    /// </summary>
    public interface IPeriodicity
    {
        /// <summary>
        ///     Gets when the digit starts inside a period time SDMX Time. (For SDMX Time Period)
        ///     e.g. in Quarterly the digit x is second character "Qx" so starting from 0 it is 1
        /// </summary>
        byte DigitStart { get; }

        /// <summary>
        ///     Gets the format of the period for using it with int.ToString(string format,NumberFormatInfo)
        ///     <see cref="System.Int32" />
        ///     E.g. for monthly is "00" for quarterly is "\\Q0" (For SDMX TIme Period)
        /// </summary>
        string Format { get; }

        /// <summary>
        ///     Gets the <see cref="GesmesPeriod" />
        /// </summary>
        GesmesPeriod Gesmes { get; }

        /// <summary>
        ///     Gets the number of months in a period e.g. 1 for Monthly, 3 for quarterly (For SDMX Time Period)
        /// </summary>
        byte MonthsPerPeriod { get; }

        /// <summary>
        ///     Gets the number of periods in a period e.g. 12 for monthly (For SDMX Time Period)
        /// </summary>
        short PeriodCount { get; }

        /// <summary>
        ///     Gets the period prefix if any
        /// </summary>
        char PeriodPrefix { get; }

        /// <summary>
        ///     Gets the time format
        /// </summary>
        TimeFormat TimeFormat { get; }

        /// <summary>
        ///     Add period to the specified <paramref name="dateTime" /> and returns the result.
        /// </summary>
        /// <param name="dateTime">
        ///     The date time.
        /// </param>
        /// <returns>
        ///     The result of adding period to the specified <paramref name="dateTime" />
        /// </returns>
        DateTime AddPeriod(DateTime dateTime);
        /// <summary>
        ///     Add period to the specified <paramref name="dateTime" /> and returns the result.
        /// </summary>
        /// <param name="dateTime">
        ///     The date time.
        /// </param>
        /// <returns>
        ///     The result of adding period to the specified <paramref name="dateTime" />
        /// </returns>
        DateTimeOffset AddPeriod(DateTimeOffset dateTime);

        /// <summary>        
        /// </summary>
        /// <param name="dateTimeOffset"></param>
        /// <param name="numberOfPeriods"></param>
        /// <returns></returns>
        string AddPeriod(DateTimeOffset dateTimeOffset, int numberOfPeriods);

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
        DateTime ToDateTime(string sdmxPeriod, bool start);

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
        DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start);

        /// <summary>
        /// Gets a value indicating whether this is a valid period for this periodicity
        /// </summary>
        /// <param name="sdmxPeriod">
        ///     A string with the SDMX Time period
        /// </param>
        /// <returns>
        ///   <c>true</c> if the specified <paramref name="sdmxPeriod"/> is valid for this pariodicity
        /// </returns>
        bool IsValidPeriod(string sdmxPeriod);

        /// <summary>
        ///     Convert the specified <paramref name="time" /> to SDMX Time Period type representation
        /// </summary>
        /// <param name="time">
        ///     The <see cref="DateTime" /> object to convert
        /// </param>
        /// <returns>
        ///     A string with the SDMX Time Period
        /// </returns>
        string ToString(DateTime time);

        /// <summary>
        ///     Convert the specified <paramref name="time" /> to SDMX Time Period type representation,
        ///     checking if it is the start period and converting according to the start of the period
        /// </summary>
        /// <param name="time">
        ///     The <see cref="DateTime" /> object to convert
        /// </param>
        /// <param name="isStartPeriod"></param>
        /// <returns>
        ///     A string with the SDMX Time Period
        /// </returns>
        string ToString(DateTimeOffset time, bool isStartPeriod = true);

        /// <summary>
        /// Converts the specified period to a Date Time with duration.
        /// </summary>
        /// <param name="sdmxPeriod">The SDMX period.</param>
        /// <param name="isStart"></param>
        /// <returns>The <see cref="DateTimeOffsetDuration"/>.</returns>
        DateTimeOffsetDuration ToDateTimeOffsetDuration(string sdmxPeriod, bool isStart = true);

        /// <summary>
        /// Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        /// <param name="dateDuration">Duration of the date.</param>
        /// <returns>A <see cref="System.String" /> that represents this instance.</returns>
        string ToString(DateTimeOffsetDuration dateDuration);
      
        /// <summary>
        /// Returns the begining of a period according to SDMX rules
        /// e.g. for 2006-01-15 and monthly periodicity it returns 2016-02, for annual 2007 and for quarterly 2006-Q2.
        /// </summary>
        /// <param name="startPeriod"></param>
        /// <returns>The normalized start period</returns>
        DateTimeOffset EnsureBeginingOfPeriod(DateTimeOffset startPeriod);

        /// <summary>
        /// Gets the complete SDMX date-time format used by this periodicity.
        /// </summary>
        string SdmxDateTimeFormat { get; }
    }
}