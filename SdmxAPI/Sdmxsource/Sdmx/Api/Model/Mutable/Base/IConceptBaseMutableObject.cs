// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptBaseMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConceptBaseMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    /// <summary>
    ///     The ConceptBaseMutableObject interface.
    /// </summary>
    public interface IConceptBaseMutableObject : INameableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether stand alone concept.
        /// </summary>
        bool StandaloneConcept { get; }

        #endregion
    }
}