// -----------------------------------------------------------------------
// <copyright file="IObservation.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     An Observation is a data element that defines a time and value, an Observation may also have attributes attached to
    ///     it.
    ///     <p />
    ///     An Observation can be compared to another, with regards to time.  An observation with a later time period, will
    ///     return a value > 1
    /// </summary>
    public interface IObservation : IAttributable, IComparable<IObservation>
    {
        /// <summary>
        ///     Gets a copy of the annotations.
        /// </summary>
        /// <value>
        ///     The annotations.
        /// </value>
        IList<IAnnotation> Annotations { get; }

        /// <summary>
        ///     Gets a value indicating whether the is a cross sectional observation,
        ///     the call to get the observation time will still return the observation time of the cross section, also
        ///     available on the series key, however there is an additional cross sectional attribute available
        /// </summary>
        /// <value> </value>
        bool CrossSection { get; }

        /// <summary>
        ///     Gets the cross sectional key value
        /// </summary>
        /// <value> </value>
        IKeyValue CrossSectionalValue { get; }

        /// <summary>
        ///     Gets the observation time as a Date Object
        /// </summary>
        /// <value> </value>
        DateTime? ObsAsTimeDate { get; }

        /// <summary>
        ///     Gets the value of the observation
        /// </summary>
        /// <value> </value>
        string ObservationValue { get; }

        /// <summary>
        ///     Gets the observation time in a SDMX time format
        /// </summary>
        /// <value> </value>
        string ObsTime { get; }

        /// <summary>
        ///     Gets the time format the observation value is in
        /// </summary>
        /// <value> </value>
        TimeFormat ObsTimeFormat { get; }

        /// <summary>
        ///     Gets the parent series key for this observation.  The returned object can not be null.
        /// </summary>
        IKeyable SeriesKey { get; }
    }
}