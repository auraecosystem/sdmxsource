// -----------------------------------------------------------------------
// <copyright file="IMetadataSet.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The MetadataSet interface.
    /// </summary>
    public interface IMetadataSet : ISdmxObject
    {
        /// <summary>
        ///     Gets reference to the DataProvider
        /// </summary>
        /// <value> </value>
        ICrossReference DataProviderReference { get; }

        /// <summary>
        ///     Gets a reference to the metadata structure that defines the structure of this metadata set. Mandatory
        /// </summary>
        ICrossReference MsdReference { get; }

        /// <summary>
        ///     Gets a list of names for this component - will return an empty list if no Names exist.
        ///     <remarks>
        ///         The list is a copy so modifying the returned list will not be reflected in the IdentifiableBean instance
        ///     </remarks>
        /// </summary>
        /// <returns></returns>
        IList<ITextTypeWrapper> Names { get; }

        /// <summary>
        ///     Gets  the publication period
        /// </summary>
        /// <value> </value>
        object PublicationPeriod { get; }

        /// <summary>
        ///     Gets the four digit ISo 8601 year of publication
        /// </summary>
        ISdmxDate PublicationYear { get; }

        /// <summary>
        ///     Gets the inclusive start time of the data reported in the metadata set
        /// </summary>
        /// <value> </value>
        ISdmxDate ReportingBeginDate { get; }

        /// <summary>
        ///     Gets  the inclusive end time of the data reported in the metadata set
        /// </summary>
        /// <value> </value>
        ISdmxDate ReportingEndDate { get; }

        /// <summary>
        ///     Gets the reports.
        /// </summary>
        IList<IMetadataReport> Reports { get; }

        /// <summary>
        ///     Gets an identification for the metadata set
        /// </summary>
        string SetId { get; }

        /// <summary>
        ///     Gets a list of metadata sets, built from this metadata set and metadata reports.  Each metadata set has one
        ///     metadata report in it.
        /// </summary>
        IList<IMetadataSet> SplitReports { get; }

        /// <summary>
        ///     Gets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        /// <value> </value>
        ISdmxDate ValidFromDate { get; }

        /// <summary>
        ///     Gets the inclusive end time of the validity of the info in the metadata set.
        /// </summary>
        /// <value>  </value>
        ISdmxDate ValidToDate { get; }
    }
}