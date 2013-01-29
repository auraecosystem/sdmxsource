// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodelistMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The CodelistMutableObjectBase interface.
    /// </summary>
    public interface ICodelistMutableObjectBase : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the codes.
        /// </summary>
        IList<ICodeMutableObjectBase> Codes { get; }

        #endregion
    }
}