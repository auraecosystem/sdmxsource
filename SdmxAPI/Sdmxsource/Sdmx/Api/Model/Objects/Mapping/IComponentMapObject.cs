// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponentMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Component Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Component Map
    /// </summary>
    public interface IComponentMapObject : IAnnotableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the map concept ref.
        /// </summary>
        string MapConceptRef { get; }

        /// <summary>
        ///     Gets the map target concept ref.
        /// </summary>
        string MapTargetConceptRef { get; }

        /// <summary>
        ///     Gets the rep map ref.
        /// </summary>
        IRepresentationMapRef RepMapRef { get; }

        #endregion
    }
}