// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PeriodicityFactory.cs" company="EUROSTAT">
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
//   The periodicity factory.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// The periodicity factory.
    /// </summary>
    public static class PeriodicityFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// The create.
        /// </summary>
        /// <param name="timeFormat">
        /// The time format.
        /// </param>
        /// <returns>
        /// The <see cref="IPeriodicity"/>.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Throws ArgumentOutOfRangeException
        /// </exception>
        public static IPeriodicity Create(TimeFormatEnumType timeFormat)
        {
            switch (timeFormat)
            {
                case TimeFormatEnumType.Year:
                    return Annual.Instance;
                case TimeFormatEnumType.HalfOfYear:
                    return Semester.Instance;
                case TimeFormatEnumType.ThirdOfYear:
                    return TriAnnual.Instance;
                case TimeFormatEnumType.QuarterOfYear:
                    return Quarterly.Instance;
                case TimeFormatEnumType.Month:
                    return Monthly.Instance;
                case TimeFormatEnumType.Week:
                    return Weekly.Instance;
                case TimeFormatEnumType.Date:
                    return Daily.Instance;
                case TimeFormatEnumType.DateTime:
                case TimeFormatEnumType.Hour:
                    return Hourly.Instance;
                default:
                    throw new ArgumentOutOfRangeException("timeFormat");
            }
        }

        #endregion
    }
}