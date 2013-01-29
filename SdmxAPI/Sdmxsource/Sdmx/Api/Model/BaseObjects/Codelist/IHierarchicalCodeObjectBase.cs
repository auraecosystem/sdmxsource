// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHierarchicalCodeObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The HierarchicalCodeObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

    #endregion

    /// <summary>
    ///     The HierarchicalCodeObjectBase interface.
    /// </summary>
    public interface IHierarchicalCodeObjectBase : IIdentifiableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the code.
        /// </summary>
        ICode Code { get; }

        /// <summary>
        ///     Gets the code refs.
        /// </summary>
        IList<IHierarchicalCodeObjectBase> CodeRefs { get; }

        #endregion
    }
}