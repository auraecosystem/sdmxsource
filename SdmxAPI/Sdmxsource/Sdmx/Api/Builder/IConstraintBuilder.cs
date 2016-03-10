// -----------------------------------------------------------------------
// <copyright file="IConstraintBuilder.cs" company="EUROSTAT">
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
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The ConstraintBuilder interface.
    /// </summary>
    public interface IConstraintBuilder
    {
        /// <summary>
        ///     Build constraint.
        /// </summary>
        /// <param name="dataReaderEngine">
        ///     The data reader engine.
        /// </param>
        /// <param name="attachment">
        ///     The attachment.
        /// </param>
        /// <param name="dataSourceAttachment">
        ///     The data source attachment.
        /// </param>
        /// <param name="indexAttributes">
        ///     The index attributes.
        /// </param>
        /// <param name="indexDataset">
        ///     The index dataset.
        /// </param>
        /// <param name="indexReportingPeriod">
        ///     The index reporting period.
        /// </param>
        /// <param name="indexTimeSeries">
        ///     The index time series.
        /// </param>
        /// <param name="definingDataPresent">
        ///     The defining data present.
        /// </param>
        /// <param name="refParameters">
        ///     The ref parameters.
        /// </param>
        /// <returns>
        ///     The <see cref="IContentConstraintObject" /> .
        /// </returns>
        IContentConstraintObject BuildConstraint(
            IDataReaderEngine dataReaderEngine, 
            IStructureReference attachment, 
            IDataSource dataSourceAttachment, 
            bool indexAttributes, 
            bool indexDataset, 
            bool indexReportingPeriod, 
            bool indexTimeSeries, 
            bool definingDataPresent, 
            IMaintainableRefObject refParameters);
    }
}