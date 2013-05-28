// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexStructureQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A ComplexStructureQuery defines very complex search rules for finding structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    /// <summary>
    /// A ComplexStructureQuery defines very complex search rules for finding structures
    /// </summary>
    public interface IComplexStructureQuery
    {
        #region Public Properties

        /// <summary>
        /// Gets the information about the response detail, and which referenced artefacts should be referenced in the response
        /// </summary>
        IComplexStructureQueryMetadata StructureQueryMetadata { get; }

        /// <summary>
        /// Gets the query parameters used to identify the structure(s) begin queried for - this can not be null
        /// </summary>
        IComplexStructureReferenceObject StructureReference { get; }

        #endregion
    }
}
