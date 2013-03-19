// -----------------------------------------------------------------------
// <copyright file="IComplexIdentifiableReferenceObject.cs" company="">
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
    public interface IComplexIdentifiableReferenceObject : IComplexTextReference
    {
        /// <summary>
        /// Gets the Id of the item to be returned
        /// </summary>
        IComplexTextReference Id { get; }

        /// <summary>
        /// Gets a child reference, null if there is not child reference 
        /// </summary>
        IComplexIdentifiableReferenceObject ChildReference { get; }

    }
}
