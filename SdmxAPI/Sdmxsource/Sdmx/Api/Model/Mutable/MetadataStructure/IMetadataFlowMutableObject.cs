// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataFlowMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataFlowMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The MetadataFlowMutableObject interface.
    /// </summary>
    public interface IMetadataFlowMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a Object which can not be modified, modifications to the mutable Object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IMetadataFlow ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the metadata structure ref.
        /// </summary>
        IStructureReference MetadataStructureRef { get; set; }

        #endregion
    }
}