// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodelistMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    /// <summary>
    ///     The CodelistMapMutableObject interface.
    /// </summary>
    public interface ICodelistMapMutableObject : IItemSchemeMapMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the src alias.
        /// </summary>
        string SrcAlias { get; set; }

        /// <summary>
        ///     Gets or sets the target alias.
        /// </summary>
        string TargetAlias { get; set; }

        #endregion
    }
}