// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableTarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The IdentifiableTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The IdentifiableTarget interface.
    /// </summary>
    public interface IIdentifiableTarget : IComponent
    {
        #region Public Properties

        /// <summary>
        ///     Gets the referenced structure type.
        /// </summary>
        SdmxStructureType ReferencedStructureType { get; }

        #endregion
    }
}