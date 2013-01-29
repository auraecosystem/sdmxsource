// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRepresentationMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The RepresentationMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The RepresentationMutableObject interface.
    /// </summary>
    public interface IRepresentationMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the representation.
        /// </summary>
        IStructureReference Representation { get; set; }

        /// <summary>
        ///     Gets or sets the text format.
        /// </summary>
        ITextFormatMutableObject TextFormat { get; set; }

        #endregion
    }
}