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
        ///     Gets the structure reference, which defines the agency, id, version and structure type of the structure being queried
        /// </summary>
        /// <value> </value>
        IStructureQueryMetadata StructureQueryMetadata { get; }

        /// <summary>
        ///     Gets the reference detail for this structure query, can not be null
        /// </summary>
        /// <value> </value>
        IStructureReference StructureReference { get; }

        #endregion
    }
}