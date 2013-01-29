// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHierarchicalCodelistObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A hierarchical codelist is made up of one or more hierarchies,
//   each containing codes, which can be hierarchical, where the definition
//   of each code is in a SDMX codelist.
//   <p />
//   Note that the hierarchical codelist allows the same code to be used in more than one hierarchy.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;

    #endregion

    /// <summary>
    ///     A hierarchical codelist is made up of one or more hierarchies,
    ///     each containing codes, which can be hierarchical, where the definition
    ///     of each code is in a SDMX codelist.
    ///     <p />
    ///     Note that the hierarchical codelist allows the same code to be used in more than one hierarchy.
    /// </summary>
    public interface IHierarchicalCodelistObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the set of hierarchies that this hierarchical codelist
        ///     has reference to
        /// </summary>
        IHierarchyObjectBaseSet<IHierarchicalCodelistObjectBase> Hierarchies { get; }

        #endregion
    }
}