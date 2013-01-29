// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Codelist Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    /// <summary>
    ///     Represents an SDMX Codelist Map
    /// </summary>
    public interface ICodelistMapObject : IItemSchemeMapObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the src alias.
        /// </summary>
        string SrcAlias { get; }

        /// <summary>
        ///     Gets the target alias.
        /// </summary>
        string TargetAlias { get; }

        #endregion
    }
}