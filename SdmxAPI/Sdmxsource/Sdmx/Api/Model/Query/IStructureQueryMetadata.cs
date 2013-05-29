// -----------------------------------------------------------------------
// <copyright file="IStructureQueryMetadata.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// Contains information about a Structure Query.  The information includes the response detail, 
    /// and which referenced artefacts should be  referenced in the response
    /// </summary>
    public interface IStructureQueryMetadata
    {
        /// <summary>
        /// Gets true if this is a query for all of the latest versions of the given artefacts
        /// </summary>
        bool IsReturnLatest { get; }


        /// <summary>
        /// Gets the query detail for this structure query, can not be null
        /// </summary>
        StructureQueryDetail StructureQueryDetail { get; }

        /// <summary>
        /// Gets the reference detail for this structure query, can not be null
        /// </summary>
        StructureReferenceDetail StructureReferenceDetail { get; }

        /// <summary>
        /// Gets the specific structure reference if STRUCTURE_REFERENCE_DETAIL == SPECIFIC, otherwise null 
        /// </summary>
        SdmxStructureType SpecificStructureReference { get; }

    }
}
