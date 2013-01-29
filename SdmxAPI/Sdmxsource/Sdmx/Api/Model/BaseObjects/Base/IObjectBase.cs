// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ObjectBase interface.
    /// </summary>
    public interface IObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        ISdmxObject BuiltFrom { get; }

        #endregion
    }
}