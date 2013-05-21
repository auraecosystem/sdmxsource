// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexStructureQueryMetadata.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
// Contains information about a Complex Structure Query.  The information includes the response detail, 
// and which referenced artefacts should be referenced in the response
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// Contains information about a Complex Structure Query.  The information includes the response detail, 
    /// and which referenced artefacts should be referenced in the response
    /// </summary>
    public interface IComplexStructureQueryMetadata
    {
        #region Public Methods and Operators

        /// <summary>
        /// Return true if the matched artefact should be returned in the query result besides the referenced artefacts.
        /// </summary>
        /// <returns>
        /// The return value
        /// </returns>
        bool IsReturnedMatchedArtefact();

        /// <summary>
        /// Returns the query detail for this structure query, can not be null
        /// </summary>
        /// <returns>
        /// The query detail
        /// </returns>
        ComplexStructureQueryDetail GetStructureQueryDetail();

        /// <summary>
        /// Returns the query details for the resolved references, can not be null
        /// </summary>
        /// <returns>
        /// The query details
        /// </returns>
        ComplexMaintainableQueryDetail GetReferencesQueryDetail();

        /// <summary>
        /// Returns the reference detail for this structure query, can not be null
        /// </summary>
        /// <returns>
        /// The reference detail
        /// </returns>
        StructureReferenceDetail GetStructureReferenceDetail();

        /// <summary>
        /// If STRUCTURE_REFERENCE_DETAIL == SPECIFIC, this method will return the specific structures for getting references, returns null otherwise
        /// </summary>
        /// <returns>
        /// The specific structures
        /// </returns>
        IList<SdmxStructureType> GetReferenceSpecificStructures();

        #endregion
    }
}
