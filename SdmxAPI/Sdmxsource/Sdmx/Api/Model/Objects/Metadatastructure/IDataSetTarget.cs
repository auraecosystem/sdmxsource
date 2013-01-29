// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataSetTarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataSetTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The DataSetTarget interface.
    /// </summary>
    public interface IDataSetTarget : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the text type.
        /// </summary>
        TextType TextType { get; }

        #endregion
    }
}