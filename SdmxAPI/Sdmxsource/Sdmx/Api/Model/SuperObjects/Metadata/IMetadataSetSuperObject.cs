// -----------------------------------------------------------------------
// <copyright file="IMetadataSetSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     The MetadataSetBase interface.
    /// </summary>
    public interface IMetadataSetSuperObject : ISuperObject
    {
        /// <summary>
        ///     Gets the IMetadataSet that was used to build this Base Object.
        ///     Override from parent
        /// </summary>
        new IMetadataSet BuiltFrom { get; }

        /// <summary>
        ///     Gets DataProvider
        /// </summary>
        IDataProvider DataProvider { get; }

        /// <summary>
        ///     Gets  the metadata structure that defines the structure of this metadata set.
        ///     Mandatory
        /// </summary>
        IMetadataStructureDefinitionObject MetadataStructure { get; }

        /// <summary>
        ///     Gets the publication period
        /// </summary>
        object PublicationPeriod { get; }

        /// <summary>
        ///     Gets the four digit ISo 8601 year of publication
        /// </summary>
        ISdmxDate PublicationYear { get; }

        /// <summary>
        ///     Gets  the inclusive start time of the data reported in the metadata set
        /// </summary>
        ISdmxDate ReportingBeginDate { get; }

        /// <summary>
        ///     Gets the inclusive end time of the data reported in the metadata set
        /// </summary>
        ISdmxDate ReportingEndDate { get; }

        /// <summary>
        ///     Gets the reports.
        /// </summary>
        IList<IMetadataReportSuperObject> Reports { get; }

        /// <summary>
        ///     Gets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        ISdmxDate ValidFromDate { get; }

        /// <summary>
        ///     Gets the inclusive end time of the validity of the info in the metadata set
        /// </summary>
        ISdmxDate ValidToDate { get; }
    }
}