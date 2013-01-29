// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRepresentation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Representation, this Object references a TextFormat and / or a Codelist to define how the data should be
//   represented
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Representation, this Object references a TextFormat and / or a Codelist to define how the data should be
    ///     represented
    /// </summary>
    public interface IRepresentation : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the codelist reference, returns null if there is no reference
        /// </summary>
        /// <value> </value>
        ICrossReference RepresentationRef { get; }

        /// <summary>
        ///     Gets the text format.
        /// </summary>
        ITextFormat TextFormat { get; }

        #endregion
    }
}