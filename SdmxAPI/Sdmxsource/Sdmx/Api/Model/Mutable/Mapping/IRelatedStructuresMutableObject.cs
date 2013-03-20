// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRelatedStructuresMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The RelatedStructuresMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The RelatedStructuresMutableObject interface.
    /// </summary>
    public interface IRelatedStructuresMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///    Gets or sets  the category scheme ref.
        /// </summary>
        IList<IStructureReference> CategorySchemeRef { get; set; }

        /// <summary>
        ///    Gets or sets the concept scheme ref.
        /// </summary>
        IList<IStructureReference> ConceptSchemeRef { get; set; }

        /// <summary>
        ///    Gets or sets the data structure ref.
        /// </summary>
        IList<IStructureReference> DataStructureRef { get; set; }

        /// <summary>
        ///    Gets or sets the hierarchical codelist ref.
        /// </summary>
        IList<IStructureReference> HierCodelistRef { get; set; }

        /// <summary>
        ///    Gets or sets the metadata structure ref.
        /// </summary>
        IList<IStructureReference> MetadataStructureRef { get; set; }

        /// <summary>
        ///    Gets or sets the org scheme ref.
        /// </summary>
        IList<IStructureReference> OrgSchemeRef { get; set; }

        #endregion
    }
}