// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Concept
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Conceptscheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Concept
    /// </summary>
    public interface IConceptObject : IItemObject, IConceptBaseObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the core representation for this concept
        /// </summary>
        /// <value> null if no core representation is defined </value>
        IRepresentation CoreRepresentation { get; }

        /// <summary>
        ///     Gets the ISO concept reference for this concept
        /// </summary>
        /// <value> null if no ISO concept reference is defined </value>
        ICrossReference IsoConceptReference { get; }

        /// <summary>
        ///     Gets the parent concept agency
        /// </summary>
        /// <value> null if no concept agency is defined </value>
        string ParentAgency { get; }

        /// <summary>
        ///     Gets the parent concept Id
        /// </summary>
        /// <value> null if no concept agency is defined </value>
        string ParentConcept { get; }

        #endregion
    }
}