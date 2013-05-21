// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureWithReferencesManager.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
// Provides a mechanism to query for a structure, and include the full structure tree in the response
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.CrossReference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    /// Provides a mechanism to query for a structure, and include the full structure tree in the response
    /// </summary>
    public interface IStructureWithReferencesManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the given structure, along with all the structures that it references
        /// </summary>
        /// <param name="sRef">
        /// The structure reference
        /// </param>
        /// <returns>
        /// The structure
        /// </returns>
        ISdmxObjects GetStructureWithReferences(IStructureReference sRef);

        #endregion
    }
}
