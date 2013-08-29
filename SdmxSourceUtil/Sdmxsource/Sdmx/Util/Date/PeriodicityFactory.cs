// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PeriodicityFactory.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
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