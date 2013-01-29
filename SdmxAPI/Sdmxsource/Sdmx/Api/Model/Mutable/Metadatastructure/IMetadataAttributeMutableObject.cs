// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataAttributeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataAttributeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Metadatastructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The MetadataAttributeMutableObject interface.
    /// </summary>
    public interface IMetadataAttributeMutableObject : IComponentMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the max occurs.
        /// </summary>
        int? MaxOccurs { get; set; }

        /// <summary>
        ///     Gets the metadata attributes.
        /// </summary>
        IList<IMetadataAttributeMutableObject> MetadataAttributes { get; }

        /// <summary>
        ///     Gets or sets the min occurs.
        /// </summary>
        int? MinOccurs { get; set; }

        /// <summary>
        ///     Gets or sets the presentational.
        /// </summary>
        TertiaryBool Presentational { get; set; }

        #endregion
    }
}