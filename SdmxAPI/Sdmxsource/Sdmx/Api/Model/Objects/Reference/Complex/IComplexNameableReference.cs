// -----------------------------------------------------------------------
// <copyright file="IComplexNameableReference.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IComplexNameableReference
    {
        /// <summary>
        /// Gets the structure type that is being referenced, this can not be nill
        /// </summary>
        SdmxStructureType ReferencedStructureType { get; }

        /// <summary>
        /// Gets a list of annotation references
        /// </summary>
        IList<IComplexAnnotationReference> AnnotationReferences { get; }

        /// <summary>
        /// Gets name references
        /// </summary>
        /// <returns></returns>
        IList<IComplexTextReference> NameReferences { get; }

        /// <summary>
        /// Gets a copy of the Map containing local-values defining a description reference for a Nameable Object
        /// </summary>
        IList<IComplexTextReference> DescriptionReferences { get; }

    }
}
