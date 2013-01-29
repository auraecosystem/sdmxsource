// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableTargetMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The IdentifiableTargetMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Metadatastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The IdentifiableTargetMutableObject interface.
    /// </summary>
    public interface IIdentifiableTargetMutableObject : IComponentMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the referenced structure type.
        /// </summary>
        SdmxStructureType ReferencedStructureType { get; set; }

        #endregion
    }
}