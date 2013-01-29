// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHierarchicalCodelistMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The HierarchicalCodelistMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The HierarchicalCodelistMutableObjectBase interface.
    /// </summary>
    public interface IHierarchicalCodelistMutableObjectBase : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the hierarchies.
        /// </summary>
        ISet<IHierarchyMutableObjectBase> Hierarchies { get; }

        #endregion
    }
}