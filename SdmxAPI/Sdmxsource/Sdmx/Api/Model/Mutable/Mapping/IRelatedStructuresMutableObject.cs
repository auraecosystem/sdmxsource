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
        ///     Gets the category scheme ref.
        /// </summary>
        IList<IStructureReference> CategorySchemeRef { get; }

        /// <summary>
        ///     Gets the concept scheme ref.
        /// </summary>
        IList<IStructureReference> ConceptSchemeRef { get; }

        /// <summary>
        ///     Gets the data structure ref.
        /// </summary>
        IList<IStructureReference> DataStructureRef { get; }

        /// <summary>
        ///     Gets the hierarchical codelist ref.
        /// </summary>
        IList<IStructureReference> HierCodelistRef { get; }

        /// <summary>
        ///     Gets the metadata structure ref.
        /// </summary>
        IList<IStructureReference> MetadataStructureRef { get; }

        /// <summary>
        ///     Gets the org scheme ref.
        /// </summary>
        IList<IStructureReference> OrgSchemeRef { get; }

        #endregion
    }
}