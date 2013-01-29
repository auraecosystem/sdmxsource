// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptSchemeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConceptSchemeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;

    #endregion

    /// <summary>
    ///     The ConceptSchemeMutableObject interface.
    /// </summary>
    public interface IConceptSchemeMutableObject : IItemSchemeMutableObject<IConceptMutableObject>
    {
        #region Public Properties

        /// <summary>
        ///     Gets a representation of itself in a Object which can not be modified, modifications to the mutable Object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IConceptSchemeObject ImmutableInstance { get; }

        #endregion
    }
}