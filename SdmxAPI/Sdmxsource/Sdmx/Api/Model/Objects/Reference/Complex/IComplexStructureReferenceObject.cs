// -----------------------------------------------------------------------
// <copyright file="IComplexStructureReferenceObject.cs" company="">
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
    /// TODO: Update summary.
    /// </summary>
    public interface IComplexStructureReferenceObject : IComplexNameableReference
    {
        /// <summary>
        ///  Returns the child reference
        /// </summary>
        IComplexIdentifiableReferenceObject ChildReference { get; }
    }
}
