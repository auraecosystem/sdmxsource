// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents a query for Maintainable Structure(s) and maps to the SDMX REST query
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Represents a query for Maintainable Structure(s) and maps to the SDMX REST query
    /// </summary>
    public interface IStructureQuery
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether the is a query for all of the latest versions of the given artefacts
        /// </summary>
        bool ReturnLatest { get; }

        /// <summary>
        ///     Gets the SpecificStructureReference value.
        ///     If STRUCTURE_REFERENCE_DETAIL == SPECIFIC, this method will return the specific structure reference, returns null otherwise
        /// </summary>
        /// <value> </value>
        SdmxStructureType SpecificStructureReference { get; }

        /// <summary>
        ///     Gets the query detail for this structure query, can not be null
        /// </summary>
        /// <value> </value>
        StructureQueryDetail StructureQueryDetail { get; }

        /// <summary>
        ///     Gets the structure reference, which defines the agency, id, version and structure type of the structure being queried
        /// </summary>
        /// <value> </value>
        IStructureReference StructureReference { get; }

        /// <summary>
        ///     Gets the reference detail for this structure query, can not be null
        /// </summary>
        /// <value> </value>
        StructureReferenceDetail StructureReferenceDetail { get; }

        #endregion
    }
}