// -----------------------------------------------------------------------
// <copyright file="IComplexStructureQuery.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// A ComplexStructureQuery defines very complex search rules for finding structures
    /// </summary>
    public interface IComplexStructureQuery
    {
        /// <summary>
        /// Gets the information about the response detail, and which referenced artefacts should be referenced in the response
        /// </summary>
        IStructureQueryMetadata StructureQueryMetadata { get; }

        /// <summary>
        /// Gets the query parameters used to identify the structure(s) begin queried for - this can not be null
        /// </summary>
        IComplexStructureReferenceObject StructureReference { get; }
    }
}
