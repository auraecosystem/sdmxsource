// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptSchemeMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConceptSchemeMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.ConceptScheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The ConceptSchemeMutableObjectBase interface.
    /// </summary>
    public interface IConceptSchemeMutableObjectBase : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the concepts.
        /// </summary>
        ISet<IConceptMutableObjectBase> Concepts { get; }

        #endregion
    }
}