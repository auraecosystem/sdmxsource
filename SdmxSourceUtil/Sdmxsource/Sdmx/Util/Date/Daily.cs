// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Daily.cs" company="EUROSTAT">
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
//   Daily frequency
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// Daily frequency
    /// </summary>
    public class Daily : BasePeriodicity, IPeriodicity
    {
        #region Constants

        /// <summary>
        /// The SDMX date format
        /// </summary>
        public const string SdmxDateTimeFormat = "yyyy-MM-dd";

        /// <summary>
        /// When the period digit starts
        /// </summary>
        private const byte DigitStartIndex = 0;

        /// <summary>
        /// The number of months in a period
        /// </summary>
        private const byte NumberOfMonths = 0;

        /// <summary>
        /// The number of months in a period
        /// </summary>
        private const short NumberOfPeriods = 365;

        /// <summary>
        /// The SDMX period only format
        /// </summary>
        private const string SdmxFormat = "00";

        #endregion

        #region Static Fields

        /// <summary>
        /// Gesmes period information
        /// </summary>
        private static readonly GesmesPeriod _gesmesPeriod = new GesmesPeriod
            {
                DateFormat = GesmesPeriodCode.Daily, 
                RangeFormat = GesmesPeriodCode.RangeDaily, 
                PeriodFormat = SdmxFormat, 
                PeriodMax = 31
            };

        /// <summary>
        /// The singleton instance
        /// </summary>
        private static readonly Daily _instance = new Daily();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Prevents a default instance of the <see cref="Daily" /> class from being created. 
        /// Initialize a new instance of the <see cref="Daily" /> class
        /// </summary>
        private Daily()
            : base(TimeFormatEnumType.Date)
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the singleton instance
        /// </summary>
        public static Daily Instance
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Gets when the digit starts inside a period time SDMX Time. (For SDMX TIme Period)
        /// e.g. in Quarterly the digit x is second character "Qx" so starting from 0 it is 1
        /// </summary>
        public byte DigitStart
        {
            get
            {
                return DigitStartIndex;
            }
        }

        /// <summary>
        /// Gets the format of the period for using it with int.ToString(string format,NumberFormatInfo) <see cref="System.Int32" />
        /// E.g. for monthly is "00" for quarterly is "\\Q0" (For SDMX TIme Period)
        /// </summary>
        public string Format
        {
            get
            {
                return SdmxFormat;
            }
        }

        /// <summary>
        /// Gets the frequency code
        /// </summary>
        public char FrequencyCode
        {
            get
            {
                return FrequencyConstants.Daily;
            }
        }

        /// <summary>
        /// Gets the <see cref="GesmesPeriod" />
        /// </summary>
        public GesmesPeriod Gesmes
        {
            get
            {
                return _gesmesPeriod;
            }
        }

        /// <summary>
        /// Gets the number of months in a period e.g. 1 for Monthly, 3 for quarterly (For SDMX TIme Period)
        /// </summary>
        public byte MonthsPerPeriod
        {
            get
            {
                return NumberOfMonths;
            }
        }

        /// <summary>
        /// Gets the number of periods in a period e.g. 12 for monthly (For SDMX TIme Period)
        /// </summary>
        public short PeriodCount
        {
            get
            {
                return NumberOfPeriods;
            }
        }

        /// <summary>
        /// Gets the period prefix if any
        /// </summary>
        public char PeriodPrefix
        {
            get
            {
                return FrequencyConstants.Null;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Add period to the specified <paramref name="dateTime"/> and returns the result.
        /// </summary>
        /// <param name="dateTime">
        /// The date time. 
        /// </param>
        /// <returns>
        /// The result of adding period to the specified <paramref name="dateTime"/> 
        /// </returns>
        public DateTime AddPeriod(DateTime dateTime)
        {
            return Calendar.AddDays(dateTime, 1);
        }

        /// <summary>
        /// Convert an SDMX Time Period type to a System.DateTime object
        /// </summary>
        /// <param name="sdmxPeriod">
        /// A string with the SDMX Time period 
        /// </param>
        /// <param name="start">
        /// Not used in this implementation 
        /// </param>
        /// <returns>
        /// A DateTime object 
        /// </returns>
        public DateTime ToDateTime(string sdmxPeriod, bool start)
        {
            return DateTime.Parse(sdmxPeriod, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Convert the specified <paramref name="time"/> to SDMX Time Period type representation
        /// </summary>
        /// <param name="time">
        /// The <see cref="DateTime"/> object to convert 
        /// </param>
        /// <returns>
        /// A string with the SDMX Time Period 
        /// </returns>
        public string ToString(DateTime time)
        {
            IFormatProvider fmt = CultureInfo.InvariantCulture;
            return time.ToString(SdmxDateTimeFormat, fmt);
        }

        #endregion
    }
}