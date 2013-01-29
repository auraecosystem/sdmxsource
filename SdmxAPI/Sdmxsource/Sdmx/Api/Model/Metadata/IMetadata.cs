// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadata.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The Metadata interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The Metadata interface.
    /// </summary>
    public interface IMetadata : ISdmxObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the header.
        /// </summary>
        IHeader Header { get; }

        /// <summary>
        ///     Gets the metadata set.
        /// </summary>
        IList<IMetadataSet> MetadataSet { get; }

        #endregion
    }
}