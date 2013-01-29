// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRepresentationMapRefMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The RepresentationMapRefMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The RepresentationMapRefMutableObject interface.
    /// </summary>
    public interface IRepresentationMapRefMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the codelist map.
        /// </summary>
        IStructureReference CodelistMap { get; set; }

        /// <summary>
        ///     Gets or sets the to text format.
        /// </summary>
        ITextFormatMutableObject ToTextFormat { get; set; }

        /// <summary>
        ///     Gets or sets the to value type.
        /// </summary>
        ToValue ToValueType { get; set; }

        /// <summary>
        ///     Gets the value mappings.
        /// </summary>
        IDictionary<string, string> ValueMappings { get; }

        #endregion
    }
}