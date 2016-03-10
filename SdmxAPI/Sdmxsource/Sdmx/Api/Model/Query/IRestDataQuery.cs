// -----------------------------------------------------------------------
// <copyright file="IRestDataQuery.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     This interface holds a SDMX REST Data Query.
    /// </summary>
    public interface IRestDataQuery
    {
        /// <summary>
        ///     Gets the dimension to , or null if undefined
        /// </summary>
        string DimensionAtObservation { get; }

        /// <summary>
        ///     Gets the end date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate EndPeriod { get; }

        /// <summary>
        ///     Gets the last 'n' observations, for each series key,  to return as a result of a data query
        /// </summary>
        int? FirstNObservations { get; }

        /// <summary>
        ///     Gets the dataflow reference
        /// </summary>
        IStructureReference FlowRef { get; }

        /// <summary>
        ///     Gets the first 'n' observations, for each series key, to return as a result of a data query.
        /// </summary>
        int? LastNObsertations { get; }

        /// <summary>
        ///     Gets the data provider reference, or null if ALL
        /// </summary>
        IStructureReference ProviderRef { get; }

        /// <summary>
        ///     Gets the level of detail for the returned data, or null if undefined
        /// </summary>
        DataQueryDetail QueryDetail { get; }

        /// <summary>
        ///     Gets the list of dimension code id filters, in the same order as the dimensions are defined by the DataStructure
        /// </summary>
        IList<ISet<string>> QueryList { get; }

        /// <summary>
        ///     Gets a String representation of this query, in SDMX REST format starting from Data/.
        ///     <example>
        ///         Example Data/ACY,FLOW,1.0/M.Q+P....L/ALL?detail=seriesKeysOnly
        ///     </example>
        /// </summary>
        string RestQuery { get; }

        /// <summary>
        ///     Gets the start date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate StartPeriod { get; }

        /// <summary>
        ///     Gets the updated after date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate UpdatedAfter { get; }
    }
}