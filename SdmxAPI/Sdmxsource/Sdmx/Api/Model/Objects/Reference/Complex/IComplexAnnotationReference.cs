// -----------------------------------------------------------------------
// <copyright file="IComplexAnnotationReference.cs" company="">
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
    /// ComplexAnnotationReference is used to reference annotations
    /// </summary>
    public interface IComplexAnnotationReference
    {
        /// <summary>
        /// Gets a reference parameter to the annotation type - this can be null
        /// </summary>
        IComplexTextReference TypeReference { get; }

        /// <summary>
        /// Gets a reference parameter to the annotation title - this can be null
        /// </summary>
        IComplexTextReference TitleReference { get; }

        /// <summary>
        /// Gets a reference parameter to the annotation text - this can be null
        /// </summary>
        IComplexTextReference TextReference { get; }
    }
}
