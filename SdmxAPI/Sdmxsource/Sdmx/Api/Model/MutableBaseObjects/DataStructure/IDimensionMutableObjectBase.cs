// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDimensionMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A dimension is one component of a key that together with other dimensions of the key
//   uniquely identify the observation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.DataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     A dimension is one component of a key that together with other dimensions of the key
    ///     uniquely identify the observation.
    /// </summary>
    public interface IDimensionMutableObjectBase : IComponentMutableObjectBase
    {
    }
}