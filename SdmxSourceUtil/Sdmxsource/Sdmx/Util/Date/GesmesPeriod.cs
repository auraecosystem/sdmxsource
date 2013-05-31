// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GesmesPeriod.cs" company="EUROSTAT">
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
//   This class contains information related to a GESMES/TS periodicity
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    /// This class contains information related to a GESMES/TS periodicity
    /// </summary>
    public class GesmesPeriod
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the single period time format code
        /// </summary>
        public GesmesPeriodCode DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the period number format
        /// </summary>
        public string PeriodFormat { get; set; }

        /// <summary>
        /// Gets or sets the maximum value of a period
        /// </summary>
        public int PeriodMax { get; set; }

        /// <summary>
        /// Gets or sets the extra modifiers that should be XOR'ed with <see cref="DateFormat" /> for the <see
        ///  cref="RangeTimeFormat" />
        /// </summary>
        public GesmesPeriodCode RangeFormat { get; set; }

        /// <summary>
        /// Gets the range period time format code
        /// </summary>
        public int RangeTimeFormat
        {
            get
            {
                return (int)this.RangeFormat;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the difference between <paramref name="first"/> and <paramref name="second"/>
        /// </summary>
        /// <param name="first">
        /// The first value 
        /// </param>
        /// <param name="second">
        /// The second value 
        /// </param>
        /// <returns>
        /// the difference between <paramref name="first"/> and <paramref name="second"/> 
        /// </returns>
        public int Diff(int first, int second)
        {
            if (string.IsNullOrEmpty(this.PeriodFormat))
            {
                return first - second;
            }

            int firstYear;
            int firstPeriod;
            int secondYear;
            int secondPeriod;
            if (first > 99999)
            {
                firstYear = first / 100;
                firstPeriod = first % 100;
            }
            else
            {
                firstYear = first / 10;
                firstPeriod = first % 10;
            }

            if (second > 99999)
            {
                secondYear = second / 100;
                secondPeriod = second % 100;
            }
            else
            {
                secondYear = second / 10;
                secondPeriod = second % 10;
            }

            return ((firstYear - secondYear) * this.PeriodMax) + (firstPeriod - secondPeriod);
        }

        #endregion
    }
}