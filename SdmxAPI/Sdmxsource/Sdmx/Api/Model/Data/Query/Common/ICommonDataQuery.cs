// -----------------------------------------------------------------------
// <copyright file="IComplexDataQuery.cs" company="EUROSTAT">
//   Date Created : 2013-05-21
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
// Contains all properties needed for a data query.
// Use this instead of older {@link BaseDataQuery}, {@link DataQuery} and {@link org.sdmxsource.sdmx.api.model.data.query.complex.ComplexDataQuery} interfaces.
 
using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common
{
    /// <summary>
    ///     Interface for all properties needed for a data query.
    /// </summary>
    public interface ICommonDataQuery : IBaseDataQuery
    {
        /// <summary>
        ///    get the DataType
        /// </summary>
        DataType DataType { get; }


        /// <summary>
        ///    get the Query Type
        /// </summary>
        CommonDataQueryType QueryType { get; }


        /// <summary>
        ///     Gets the Key Family (Data Structure Definition) that this query is returning data for.
        /// </summary>
        IDataStructureObject DataStructure { get; }


        /// <summary>
        ///     Gets the Dataflow that the query is returning data for.
        /// </summary>
        IDataflowObject Dataflow { get; }


        /// <summary>
        ///     Include History
        /// </summary>
        Boolean IncludeHistory();


        /// <summary>
        ///     Annotations Requested
        /// </summary>
        Boolean AnnotationsRequested();


        /// <summary>
        ///     Gets the suggested maximum response size or null if unspecified
        /// </summary>
        int? DefaultLimit { get; }


        /// <summary>
        ///     Gets the last updated time range.
        ///     This method accomplishes the following criteria: match data based on when they were last updated
        ///     The date points to the start date or the range that the queried date must occur within and/ or to the end
        ///     period of the range
        ///     It returns null if unspecified.
        /// </summary>
        IList<ITimeRange> LastUpdatedDateTimeRange { get; }


        /// <summary>
        ///     Gets the type of observations to be returned.
        ///     Defaults to ACTIVE
        /// </summary>
        ObservationAction ObservationAction { get; }


        /// <summary>
        ///     Gets the id of the dimension to be attached at the observation level,
        ///     if not specified the returned data will be time series.
        /// </summary>
        /// <value>
        ///     The dimension
        /// </value>
        string DimensionAtObservation { get; }


        /// <summary>
        ///     Gets the detail of the query.  The detail specifies whether to return just the series keys, just the data or
        ///     everything.
        ///     <p />
        ///     Defaults to FULL (everything)
        /// </summary>
        DataQueryDetail DataQueryDetail { get; }


        /// <summary>
        ///     Gets the Provision Agreement that the query is returning data for or null if unspecified
        /// </summary>
        IProvisionAgreementObject ProvisionAgreement { get; }


        /// <summary>
        ///  Returns the first 'n' observations, for each series key,  to return as a result of a data query.
        /// </summary>
        /// <returns>first 'n' observations or null if unspecified</returns>
        int? FirstNObservations { get; }


        /// <summary>
        ///  Returns the last 'n' observations, for each series key, to return as a result of a data query.
        /// </summary>
        /// <returns> last 'n' observations or null if unspecified </returns>
        int? LastNObservations { get; }


        /// <summary>
        /// Returns a list of selection groups. The list is empty if no selection groups have been added.
        /// </summary>
        List<IComplexDataQuerySelectionGroup> SelectionGroups { get; }

        /// <summary>
        /// Gets or sets, whether the metadata availability information is needed.
        /// </summary>
        bool IsMetadataAvailabilityNeeded();

    }
}