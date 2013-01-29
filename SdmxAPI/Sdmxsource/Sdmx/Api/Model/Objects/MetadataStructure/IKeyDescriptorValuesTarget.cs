// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IKeyDescriptorValuesTarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The KeyDescriptorValuesTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The KeyDescriptorValuesTarget interface.
    /// </summary>
    public interface IKeyDescriptorValuesTarget : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the text type.
        /// </summary>
        TextType TextType { get; }

        #endregion
    }
}