// -----------------------------------------------------------------------
// <copyright file="ISdmxDate.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Base
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     An SDMX date contains a Java Date, and gives access to the string representation and TIME_FORMAT which is used to
    ///     define the date
    /// </summary>
    public interface ISdmxDate 
    {
        /// <summary>
        ///     Gets a copy of the date  - this can never be null
        /// </summary>
        /// <value> </value>
        DateTime Date { get; }

        /// <summary>
        ///  return true if the returned Date resolved to the timestamp at the start of the period  
        ///  i.e. if date is 2001-Q2, the date object would resolve to April 1st 2001
        /// </summary>
        bool IsStartPeriod { get; }

        /// <summary>
        ///     Gets the Date in SDMX format
        /// </summary>
        string DateInSdmxFormat { get; }

        /// <summary>
        ///     Gets the time format for the date - returns null if this information is not present
        /// </summary>
        /// <value> </value>
        TimeFormat TimeFormatOfDate { get; }

        /// <summary>
        /// Gets the Duration, this can never be null
        /// </summary>
        TimeDuration Duration { get; }

        /// <summary>
        /// Gets the date time with an ISO 8601 offset (kind of time zone)
        /// </summary>
        DateTimeOffset DateWithOffset { get; }

        /// <summary>
        ///     Gets a value indicating whether the date is later then the date provided
        /// </summary>
        /// <param name="date">
        ///     Sdmx date
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool IsLater(ISdmxDate date);

        /// <summary>
        ///  Gets a value indicating whether the is earlier then the date provided
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        bool IsEarlier(ISdmxDate date);

        /// <summary>
        /// Returns date + duration - 1 second
        /// </summary>
        DateTime PeriodEndDate { get; }

        /// <summary>
        ///  Returns the normalized date in SDMX format.
        ///  For example, if <see cref="IsStartPeriod"/> is true and 
        ///  <see cref="RangeType"/> is <see cref="RangeType.Exclusive"/>,
        ///  it will return the next period. 
        ///  For instance, if <see cref="DateInSdmxFormat"/> is "2005-01", this method will return "2005-02".
        ///  In case <see cref="IsStartPeriod"/> is false and <see cref="RangeType"/> is <see cref="RangeType.Exclusive"/>,
        ///  it will return the previous period. For example, if <see cref="DateInSdmxFormat"/> is "2005-01", 
        ///  this method will return "2004-12".
        ///  Otherwise, it will return the same value as <see cref="DateInSdmxFormat"/>
        /// </summary>
        /// <returns>
        ///  The normalized date in SDMX format, or the same value as <see cref="DateInSdmxFormat"/> if conditions are not met.
        /// </returns>
        string NormalizedDateInSdmxFormat { get; }

        /// <summary>
        /// Gets a value indicating whether the current date is inclusive or not.
        /// The direction is determined by <see cref="IsStartPeriod"/>.
        /// </summary>
        RangeType RangeType { get; }

        /// <summary>
        /// Convert the current <see cref="ISdmxDate"/> instance to another <see cref="TimeFormat"/>.
        /// Note that converting to less granular, e.g., Annual to Monthly, periodicity will result in loss of information.
        /// </summary>
        /// <param name="format">The target periodicity.</param>
        /// <returns>A new <see cref="ISdmxDate"/> instance that uses the target periodicity.</returns>
        ISdmxDate Convert(TimeFormat format);

        /// <summary>
        /// Gets the first moment of the period.
        /// For example, for monthly period 2024-03 will return 2024-03-01.
        /// </summary>
        /// <returns>The date with timezone if set.</returns>
        DateTimeOffset FirstMomentOfPeriod { get; }

        /// <summary>
        /// Gets the last moment of the period.
        /// For example, for a monthly period "2024-03", this will return "2024-03-31".
        /// </summary>
        /// <returns>The date with timezone if set.</returns>
        DateTimeOffset LastMomentOfPeriod { get; }
    }
}