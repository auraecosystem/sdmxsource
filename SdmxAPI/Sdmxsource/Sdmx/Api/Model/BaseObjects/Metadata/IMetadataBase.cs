// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;

    #endregion

    /// <summary>
    ///     The MetadataBase interface.
    /// </summary>
    public interface IMetadataBase : IObjectBase
    {
        #region Public Properties

        /// <summary>
        /// Gets the IMetadata that was used to build this base object - Override from parent 
        /// </summary>
        new IMetadata BuiltFrom { get; }

        /// <summary>
        ///     Gets the metadata set.
        /// </summary>
        IList<IMetadataSetBase> MetadataSet { get; }

        #endregion
    }
}