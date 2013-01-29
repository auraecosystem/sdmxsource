// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConceptMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Conceptscheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The ConceptMutableObject interface.
    /// </summary>
    public interface IConceptMutableObject : IItemMutableObject, IConceptBaseMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the core representation.
        /// </summary>
        IRepresentationMutableObject CoreRepresentation { get; set; }

        /// <summary>
        ///     Gets or sets the ISO concept reference.
        /// </summary>
        IStructureReference IsoConceptReference { get; set; }

        /// <summary>
        ///     Gets or sets the parent agency.
        /// </summary>
        string ParentAgency { get; set; }

        /// <summary>
        ///     Gets or sets the parent concept.
        /// </summary>
        string ParentConcept { get; set; }

        #endregion
    }
}