// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponentMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ComponentMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ComponentMapMutableObject interface.
    /// </summary>
    public interface IComponentMapMutableObject : IAnnotableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the map concept ref.
        /// </summary>
        string MapConceptRef { get; set; }

        /// <summary>
        ///     Gets or sets the map target concept ref.
        /// </summary>
        string MapTargetConceptRef { get; set; }

        /// <summary>
        ///     Gets or sets the rep map ref.
        /// </summary>
        IRepresentationMapRefMutableObject RepMapRef { get; set; }

        #endregion
    }
}