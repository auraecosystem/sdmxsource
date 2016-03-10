// -----------------------------------------------------------------------
// <copyright file="IDataQueryFluentBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public interface IDataQueryFluentBuilder
    {
        /// <summary>
        ///     Materialize the object construction
        /// </summary>
        /// <returns>Returns a new instance of DataQuery</returns>
        IDataQuery Build();

        /// <summary>
        /// Initialize the object to create a new DataQuery instance
        /// </summary>
        /// <param name="dataStructure">The data structure.</param>
        /// <param name="dataflow">The dataflow.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder Initialize(IDataStructureObject dataStructure, IDataflowObject dataflow);

        /// <summary>
        /// Add Data Providers
        /// </summary>
        /// <param name="dataProviders">The data providers.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDataProviders(ISet<IDataProvider> dataProviders);

        /// <summary>
        /// Add Data Query Detail
        /// </summary>
        /// <param name="dataQueryDetail">The data query detail.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDataQueryDetail(DataQueryDetail dataQueryDetail);

        /// <summary>
        /// Add Data Query Selection Group
        /// </summary>
        /// <param name="dataQuerySelectionGroups">The data query selection groups.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDataQuerySelectionGroup(
            ICollection<IDataQuerySelectionGroup> dataQuerySelectionGroups);

        /// <summary>
        /// Add Data Query Selections
        /// </summary>
        /// <param name="dataQuerySelections">The data query selections.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDataQuerySelections(ISet<IDataQuerySelection> dataQuerySelections);

        /// <summary>
        /// Add Date From
        /// </summary>
        /// <param name="dateFrom">The date from.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDateFrom(DateTime dateFrom);

        /// <summary>
        /// Add Date To
        /// </summary>
        /// <param name="dateTo">The date to.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDateTo(DateTime dateTo);

        /// <summary>
        /// Add Dimension Observation At
        /// </summary>
        /// <param name="dimensionAtObservation">The dimension at observation.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithDimensionAtObservation(string dimensionAtObservation);

        /// <summary>
        /// Add First N Observations
        /// </summary>
        /// <param name="firstNObs">The first n observations</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithFirstNObs(int firstNObs);

        /// <summary>
        /// Add Last N Observations
        /// </summary>
        /// <param name="lastNObs">The last n observations</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithLastNObs(int lastNObs);

        /// <summary>
        /// Add Last Updated parameter
        /// </summary>
        /// <param name="lastUpdated">The last updated.</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithLastUpdated(ISdmxDate lastUpdated);

        /// <summary>
        /// Add Max Observations
        /// </summary>
        /// <param name="maxObs">The maximum observations</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithMaxObservations(int maxObs);

        /// <summary>
        /// Add Order Ascending
        /// </summary>
        /// <param name="orderAsc">if set to <c>true</c> [order ascending].</param>
        /// <returns>The data query fluent builder</returns>
        IDataQueryFluentBuilder WithOrderAsc(bool orderAsc);
    }
}