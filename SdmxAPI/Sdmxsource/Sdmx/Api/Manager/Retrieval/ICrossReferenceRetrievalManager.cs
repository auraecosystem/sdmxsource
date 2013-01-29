// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICrossReferenceRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CrossReferenceRetrievalManager is used to retrieve structures that cross reference or are cross referenced by the
//   given structures.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The CrossReferenceRetrievalManager is used to retrieve structures that cross reference or are cross referenced by the
    ///     given structures.
    /// </summary>
    public interface ICrossReferenceRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets a tree structure representing the identifiable and all the structures that cross reference it, and the structures that reference them, and so on.
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainable Object.
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReferencingTree"/> .
        /// </returns>
        ICrossReferencingTree GetCrossReferenceTree(IMaintainableObject maintainableObject);

        /// <summary>
        /// The get cross referenced structures.
        /// </summary>
        /// <param name="structureReference">
        /// The structure reference.
        /// </param>
        /// <param name="structuresEnum">
        /// The structures type.
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableObject}"/> .
        /// </returns>
        IList<IMaintainableObject> GetCrossReferencedStructures(
            IStructureReference structureReference, params SdmxStructureType[] structuresEnum);

        /// <summary>
        /// The get cross referenced structures.
        /// </summary>
        /// <param name="identifiable">
        /// The identifiable.
        /// </param>
        /// <param name="structuresEnum">
        /// The structures type.
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableObject}"/> .
        /// </returns>
        IList<IMaintainableObject> GetCrossReferencedStructures(
            IIdentifiableObject identifiable, params SdmxStructureType[] structuresEnum);

        /// <summary>
        /// The get cross referencing structures.
        /// </summary>
        /// <param name="structureReference">
        /// The structure reference.
        /// </param>
        /// <param name="structuresEnum">
        /// The structures type.
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableObject}"/> .
        /// </returns>
        IList<IMaintainableObject> GetCrossReferencingStructures(
            IStructureReference structureReference, params SdmxStructureType[] structuresEnum);

        /// <summary>
        /// The get cross referencing structures.
        /// </summary>
        /// <param name="identifiable">
        /// The identifiable.
        /// </param>
        /// <param name="structuresEnum">
        /// The structures type.
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableObject}"/> .
        /// </returns>
        IList<IMaintainableObject> GetCrossReferencingStructures(
            IIdentifiableObject identifiable, params SdmxStructureType[] structuresEnum);

        #endregion
    }
}