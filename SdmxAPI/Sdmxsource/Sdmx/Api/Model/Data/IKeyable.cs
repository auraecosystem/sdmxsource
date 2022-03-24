// -----------------------------------------------------------------------
// <copyright file="IKeyable.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     A Keyable is a dataset item that is represented by a Key.  The only two items are SeriesKey and GroupKey, and this
    ///     item could reflect either, to determine if this is a seriesKey use the <c>isSeries()</c> method.
    /// </summary>
    public interface IKeyable : IAttributable
    {
        /// <summary>
        ///     Gets a copy of the annotations.
        /// </summary>
        /// <value>
        ///     The annotations.
        /// </value>
        IList<IAnnotation> Annotations { get; }

        /// <summary>
        ///     Gets the concept that is being cross sectionalized on , this is only relevant if isTimeSeries() is false.
        ///     <p />
        ///     If isTimeSeries() is true, then this call will return null
        /// </summary>
        /// <value> </value>
        string CrossSectionConcept { get; }

        /// <summary>
        ///     Gets the dataflow to which this key belongs.  This may be null
        ///     if the dataflow is unknown or not applicable.
        /// </summary>
        IDataflowObject Dataflow { get; }

        /// <summary>
        ///     Gets the data structure to which this key belongs, this will not be null
        /// </summary>
        IDataStructureObject DataStructure { get; }

        /// <summary>
        ///     Gets the name (or id) of this group, if this is a group (i.e. isSeries() returns null)
        /// </summary>
        /// <value> </value>
        string GroupName { get; }

        /// <summary>
        ///     Gets the list of key values for this key
        /// </summary>
        /// <value> </value>
        IList<IKeyValue> Key { get; }

        /// <summary>
        ///     Gets the observation time as a Date Object, this is only relevant if isTimeSeries() is false.
        ///     <p />
        ///     If isTimeSeries() is true, then this call will return null
        /// </summary>
        /// <value> </value>
        DateTime? ObsAsTimeDate { get; }

        /// <summary>
        ///     Gets the observation time in a SDMX time format, this is only relevant if isTimeSeries() is false.
        ///     <p />
        ///     If isTimeSeries() is true, then this call will return null
        /// </summary>
        /// <value> </value>
        string ObsTime { get; }

        /// <summary>
        ///     Gets a value indicating whether the key belongs to a series key, if false then it belongs to a group
        /// </summary>
        /// <value> </value>
        bool Series { get; }

        /// <summary>
        ///     Gets a colon delimited string representing this key.
        ///     <p />
        ///     Example - if the Key Values are:
        ///     1. FREQ = A
        ///     2. COUNTRY = UK
        ///     3. SEX = M
        ///     <p />
        ///     The Short code would be A:UK:M
        /// </summary>
        /// <value> </value>
        string ShortCode { get; }

        /// <summary>
        ///     Gets the time format for the key, returns null if this is unknown
        /// </summary>
        /// <value> </value>
        TimeFormat TimeFormat { get; }

        /// <summary>
        ///     Gets a value indicating whether the key is a time series key, if false, then this KeyableArtifact will contain
        ///     a time
        /// </summary>
        /// <value> </value>
        bool TimeSeries { get; }

        /// <summary>
        ///     Gets the key value for the dimension Id - returns null if the dimension id is not part of the key
        /// </summary>
        /// <param name="dimensionId">
        ///     The dimension Id.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string GetKeyValue(string dimensionId);
        /// <summary>
        /// Complex Attributes
        /// </summary>
        List<Tuple<string, List<IComplexNodeValue>>> ComplexAttributes { get; set; }
    }
}