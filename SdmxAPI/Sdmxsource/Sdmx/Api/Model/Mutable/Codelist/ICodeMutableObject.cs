// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodeMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodeMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CodeMutableObject interface.
    /// </summary>
    public interface ICodeMutableObject : IItemMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the parent code.
        /// </summary>
        string ParentCode { get; set; }

        #endregion
    }
}