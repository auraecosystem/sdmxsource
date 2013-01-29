// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRepresentationMapRef.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Representation Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Representation Map
    /// </summary>
    public interface IRepresentationMapRef : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the codelist map.
        /// </summary>
        ICrossReference CodelistMap { get; }

        /// <summary>
        ///     Gets the to text format.
        /// </summary>
        ITextFormat ToTextFormat { get; }

        /// <summary>
        ///     Gets the to value type.
        /// </summary>
        ToValue ToValueType { get; }

        /// <summary>
        ///     Gets the value mappings.
        /// </summary>
        IDictionary<string, string> ValueMappings { get; }

        #endregion
    }
}