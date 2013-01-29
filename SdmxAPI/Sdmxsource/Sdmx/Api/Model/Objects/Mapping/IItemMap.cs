// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemMap.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Item Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Item Map
    /// </summary>
    public interface IItemMap : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the source id.
        /// </summary>
        string SourceId { get; }

        /// <summary>
        ///     Gets the target id.
        /// </summary>
        string TargetId { get; }

        #endregion
    }
}