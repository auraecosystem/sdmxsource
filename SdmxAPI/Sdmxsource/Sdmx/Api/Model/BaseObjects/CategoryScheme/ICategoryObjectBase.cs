// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategoryObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Category represents a statistical subject matter domain, it can have reference to a dataflow, and they can be hierarchical
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.CategoryScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;

    #endregion

    /// <summary>
    ///     A Category represents a statistical subject matter domain, it can have reference to a dataflow, and they can be hierarchical
    /// </summary>
    public interface ICategoryObjectBase : IItemObjectBase<ICategorySchemeObjectBase>, 
                                           IHierarchical<ICategoryObjectBase>
    {
    }
}