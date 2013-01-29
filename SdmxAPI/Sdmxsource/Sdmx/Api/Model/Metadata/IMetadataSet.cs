// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataSet.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataSet interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        #region Public Properties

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
        ///     Gets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        /// <value> </value>
        ISdmxDate ValidFromDate { get; }

        /// <summary>
        ///     Gets the inclusive end time of the validity of the info in the metadata set.
        /// </summary>
        /// <value>  </value>
        ISdmxDate ValidToDate { get; }

        #endregion
    }
}