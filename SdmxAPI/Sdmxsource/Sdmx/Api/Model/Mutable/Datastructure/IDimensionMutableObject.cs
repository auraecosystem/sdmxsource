// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDimensionMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DimensionMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Datastructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The DimensionMutableObject interface.
    /// </summary>
    public interface IDimensionMutableObject : IComponentMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the concept role.
        /// </summary>
        IList<IStructureReference> ConceptRole { get; }

        /// <summary>
        ///     Gets or sets a value indicating whether frequency dimension.
        /// </summary>
        bool FrequencyDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether measure dimension.
        /// </summary>
        bool MeasureDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether time dimension.
        /// </summary>
        bool TimeDimension { get; set; }

        #endregion
    }
}