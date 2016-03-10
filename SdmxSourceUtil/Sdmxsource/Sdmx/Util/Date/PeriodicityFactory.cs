// -----------------------------------------------------------------------
// <copyright file="PeriodicityFactory.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     The periodicity factory.
    /// </summary>
    public static class PeriodicityFactory
    {
        /// <summary>
        ///     The time format to periodicities dictionary
        /// </summary>
        private static readonly IDictionary<TimeFormatEnumType, IPeriodicity> _periodicities =
            new Dictionary<TimeFormatEnumType, IPeriodicity>();

        /// <summary>
        ///     Initializes static members of the <see cref="PeriodicityFactory" /> class.
        /// </summary>
        static PeriodicityFactory()
        {
            _periodicities.Add(TimeFormatEnumType.Year, new Annual());
            _periodicities.Add(TimeFormatEnumType.Month, new Monthly());
            _periodicities.Add(TimeFormatEnumType.QuarterOfYear, new Quarterly());
            _periodicities.Add(TimeFormatEnumType.HalfOfYear, new Semester());
            _periodicities.Add(TimeFormatEnumType.Date, new Daily());
            _periodicities.Add(TimeFormatEnumType.DateTime, new Hourly());
            _periodicities.Add(TimeFormatEnumType.Hour, new Hourly());
            _periodicities.Add(TimeFormatEnumType.ThirdOfYear, new TriAnnual());
            _periodicities.Add(TimeFormatEnumType.Week, new Weekly());
        }

        /// <summary>
        ///     The create.
        /// </summary>
        /// <param name="timeFormat">
        ///     The time format.
        /// </param>
        /// <returns>
        ///     The <see cref="IPeriodicity" />.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Throws ArgumentOutOfRangeException
        /// </exception>
        public static IPeriodicity Create(TimeFormatEnumType timeFormat)
        {
            IPeriodicity value;
            if (_periodicities.TryGetValue(timeFormat, out value))
            {
                return value;
            }

            throw new ArgumentOutOfRangeException("timeFormat", timeFormat, "Not supported periodicity.");
        }
    }
}