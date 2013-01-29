// --------------------------------------------------------------------------------------------------------------------
// <copyright file="INameableMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The NameableMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The NameableMutableObjectBase interface.
    /// </summary>
    public interface INameableMutableObjectBase : IIdentifiableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the descriptions.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Descriptions { get; }

        /// <summary>
        ///     Gets the names.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Names { get; }

        #endregion
    }
}