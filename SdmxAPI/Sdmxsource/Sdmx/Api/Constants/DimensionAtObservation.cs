// -----------------------------------------------------------------------
// <copyright file="DimensionAtObservation.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public enum DimensionAtObservationEnumType
    {
        /// <summary>
        ///     All types
        /// </summary>
        All, 

        /// <summary>
        ///     Time type
        /// </summary>
        Time
    }

    /// <summary>
    /// The dimension at observation class
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Constants.BaseConstantType{Org.Sdmxsource.Sdmx.Api.Constants.DimensionAtObservationEnumType}" />
    public sealed class DimensionAtObservation : BaseConstantType<DimensionAtObservationEnumType>
    {
        /// <summary>
        ///     The instances.
        /// </summary>
        private static readonly IDictionary<DimensionAtObservationEnumType, DimensionAtObservation> Instances =
            new Dictionary<DimensionAtObservationEnumType, DimensionAtObservation>
                {
                    {
                        DimensionAtObservationEnumType
                        .All, 
                        new DimensionAtObservation(
                        DimensionAtObservationEnumType
                        .All, 
                        "AllDimensions")
                    }, 
                    {
                        DimensionAtObservationEnumType
                        .Time, 
                        new DimensionAtObservation(
                        DimensionAtObservationEnumType.Time, 
                        DimensionObject.TimeDimensionFixedId)
                    }
                };

        /// <summary>
        /// The _value
        /// </summary>
        private readonly string _value;

        /// <summary>
        /// Initializes a new instance of the <see cref="DimensionAtObservation"/> class.
        /// </summary>
        /// <param name="enumType">Type of The enumeration.</param>
        /// <param name="value">The value.</param>
        public DimensionAtObservation(DimensionAtObservationEnumType enumType, string value)
            : base(enumType)
        {
            this._value = value;
        }

        /// <summary>
        ///     Gets all instances
        /// </summary>
        public static IEnumerable<DimensionAtObservation> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value
        {
            get
            {
                return this._value;
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="DimensionAtObservation" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="DimensionAtObservation" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static DimensionAtObservation GetFromEnum(DimensionAtObservationEnumType enumType)
        {
            DimensionAtObservation output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }
    }
}