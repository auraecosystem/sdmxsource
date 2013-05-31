// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GesmesPeriodCode.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   The gesmes period code.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    /// The gesmes period code.
    /// </summary>
    public enum GesmesPeriodCode
    {
        /// <summary>
        /// None (default)
        /// </summary>
        None = 0, 

        /// <summary>
        /// Time period range modifier. XOR this with the period code
        /// </summary>
        RangeModifier = 0xA4, 

        /// <summary>
        /// Annual modifier for period range. XOR this with <see cref="RangeModifier" /> and <see cref="Annual" /> to get the Annual time period range
        /// </summary>
        AnnualModifier = 0x40, 

        /// <summary>
        /// Daily modifier for period range. XOR this with <see cref="RangeModifier" /> and <see cref="Daily" /> to get the Daily time period range
        /// </summary>
        DailyModifier = 0x205, 

        /// <summary>
        /// Monthly CCYYMM
        /// </summary>
        Monthly = 610, 

        /// <summary>
        /// Annual CCYY
        /// </summary>
        Annual = 602, 

        /// <summary>
        /// Quarterly CCYYQ
        /// </summary>
        Quarterly = 608, 

        /// <summary>
        /// Biannual CCYYB
        /// </summary>
        Semester = 604, 

        /// <summary>
        /// Daily CCYYMMDD
        /// </summary>
        Daily = 102, 

        /// <summary>
        /// Weekly CCYYW
        /// </summary>
        Weekly = 616, 

        /// <summary>
        /// Up to minute detail CCYYMMDDHHMM (used in DTM+242 tag)
        /// </summary>
        Hourly = 203, 

        /// <summary>
        /// Monthly CCYYMM
        /// </summary>
        RangeMonthly = 710, 

        /// <summary>
        /// Annual CCYY
        /// </summary>
        RangeAnnual = 702, 

        /// <summary>
        /// Quarterly CCYYQ
        /// </summary>
        RangeQuarterly = 708, 

        /// <summary>
        /// Biannual CCYYB
        /// </summary>
        RangeSemester = 704, 

        /// <summary>
        /// Daily CCYYMMDD
        /// </summary>
        RangeDaily = 711, 

        /// <summary>
        /// Weekly CCYYW
        /// </summary>
        RangeWeekly = 716
    }
}