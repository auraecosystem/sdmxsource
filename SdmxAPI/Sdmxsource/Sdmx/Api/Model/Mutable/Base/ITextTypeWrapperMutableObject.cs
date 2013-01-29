// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ITextTypeWrapperMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The TextTypeWrapperMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    /// <summary>
    ///     The TextTypeWrapperMutableObject interface.
    /// </summary>
    public interface ITextTypeWrapperMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the locale.
        /// </summary>
        string Locale { get; set; }

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        string Value { get; set; }

        #endregion
    }
}