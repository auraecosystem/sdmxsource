// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodeMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodeMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The CodeMutableObjectBase interface.
    /// </summary>
    public interface ICodeMutableObjectBase : IIdentifiableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the children.
        /// </summary>
        IList<ICodeMutableObjectBase> Children { get; }

        /// <summary>
        ///     Gets or sets the parent.
        /// </summary>
        ICodeMutableObjectBase Parent { get; set; }

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        string Value { get; set; }

        #endregion
    }
}