// -----------------------------------------------------------------------
// <copyright file="IMetadataSetMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata.Mutable
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The MetadataSetMutableObject interface.
    /// </summary>
    public interface IMetadataSetMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets reference to the DataProvider
        /// </summary>
        /// <value> </value>
        IStructureReference DataProviderReference { get; set; }

        /// <summary>
        ///     Gets or sets the publication period
        /// </summary>
        /// <value></value>
        string PublicationPeriod { get; set; }

        /// <summary>
        ///     Gets or sets the four digit ISo 8601 year of publication
        /// </summary>
        /// <value> </value>
        DateTime PublicationYear { get; set; }

        /// <summary>
        ///     Gets or sets the reportingBeginDate the inclusive start time of the data reported in the metadata set
        /// </summary>
        DateTime ReportingBeginDate { get; set; }

        /// <summary>
        ///     Gets or sets the inclusive end time of the data reported in the metadata set
        /// </summary>
        /// <value>  </value>
        DateTime ReportingEndDate { get; set; }

        /// <summary>
        ///     Gets the reports.
        /// </summary>
        IList<IReportMutableObject> Reports { get; }

        /// <summary>
        ///     Gets or sets the reference to the structure in the Header above. Mandatory
        /// </summary>
        /// <value>  </value>
        string StructureRef { get; set; }

        /// <summary>
        ///     Gets or sets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        /// <value>  </value>
        DateTime ValidFromDate { get; set; }

        /// <summary>
        ///     Gets or sets the inclusive end time of the validity of the info in the metadata set
        /// </summary>
        /// <value>  </value>
        DateTime ValidToDate { get; set; }

        /// <summary>
        ///     The add report.
        /// </summary>
        /// <param name="report">
        ///     The report.
        /// </param>
        void AddReport(IReportMutableObject report);

        // FUNC footer messages
    }
}