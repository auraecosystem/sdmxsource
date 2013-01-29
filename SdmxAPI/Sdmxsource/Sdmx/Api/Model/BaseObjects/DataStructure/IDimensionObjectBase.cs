// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDimensionObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A dimension is one component of a key that together with other dimensions of the key
//   uniquely identify the observation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.DataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     A dimension is one component of a key that together with other dimensions of the key
    ///     uniquely identify the observation.
    /// </summary>
    public interface IDimensionObjectBase : IComponentObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IDimension BuiltFrom { get; }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the frequency dimension, false otherwise.
        /// </summary>
        /// <value> </value>
        bool FrequencyDimension { get; }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the measure dimension, false otherwise.
        /// </summary>
        /// <value> </value>
        bool MeasureDimension { get; }

        /// <summary>
        ///     Gets a value indicating whether time dimension.
        /// </summary>
        bool TimeDimension { get; }

        #endregion
    }
}