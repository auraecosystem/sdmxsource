// -----------------------------------------------------------------------
// <copyright file="IComplexDataQuery.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     It is a representation of a SOAP DataQuery 2.1
    /// </summary>
    public interface IComplexDataQuery : IBaseDataQuery
    {
        /// <summary>
        ///     Gets the id of the dataset from which data will be returned or null if unspecified
        /// </summary>
        string DatasetId { get; }

        /// <summary>
        ///     Gets theId. 
        ///         The Id id of the dataset requested should satisfy the condition implied by the operator this method returns.
        ///         For instance if the operator is starts_with then data from a dataset with id that starts with the
        ///         getDatasetId() result
        ///         should be returned.
        ///         Defaults to EQUAL
        /// </summary>
        TextSearch DatasetIdOperator { get; }

        /// <summary>
        ///     Gets the suggested maximum response size or null if unspecified
        /// </summary>
        int? DefaultLimit { get; }

        /// <summary>
        /// Gets the last updated time range.
        ///     This method accomplishes the following criteria :match data based on when they were last updated
        ///         The date points to the start date or the range that the queried date must occur within and/ or to the end
        ///         period of the range
        ///             It returns null if unspecified.
        /// </summary>
        IList<ITimeRange> LastUpdatedDateTimeRange { get; }

        /// <summary>
        ///     Gets the type of observations to be returned.
        ///         Defaults to ACTIVE
        /// </summary>
        ObservationAction ObservationAction { get; }

        /// <summary>
        ///     Gets the Provision Agreement that the query is returning data for or null if unspecified
        /// </summary>
        IProvisionAgreementObject ProvisionAgreement { get; }

        /// <summary>
        ///     Gets a list of selection groups. The list is empty if no selection groups have been added.
        /// </summary>
        IList<IComplexDataQuerySelectionGroup> SelectionGroups { get; }

        /// <summary>
        ///     Gets true or false depending on the existence of explicit measures
        ///     Defaults to false
        /// </summary>
        /// <returns>
        ///     The boolean
        /// </returns>
        bool HasExplicitMeasures();
    }
}