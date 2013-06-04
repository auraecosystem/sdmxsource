// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IObservation.cs" company="EUROSTAT">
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
//   An Observation is a data element that defines a time and value, an Observation may also have attributes attached to it.
//   <p />
//   An Observation can be compared to another, with regards to time.  An obesrvation with a later time period, will return a value &gt; 1
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     An Observation is a data element that defines a time and value, an Observation may also have attributes attached to it.
    ///     <p />
    ///     An Observation can be compared to another, with regards to time.  An obesrvation with a later time period, will return a value > 1
    /// </summary>
    public interface IObservation : IAttributable, IComparable<IObservation>
    {
        #region Public Properties

        /// <summary>
        /// Returns the parent series key for this observation.  The returned object can not be null.
        /// </summary>
        IKeyable SeriesKey { get; }
	
        /// <summary>
        ///     Gets a value indicating whether the is a cross sectional observation,
        ///     the call to get the obs time will still return the observation time of the cross section, also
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
        ///     Gets the value of the observation
        /// </summary>
        /// <value> </value>
        string ObservationValue { get; }

        #endregion
    }
}