// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICrossSectionalMeasure.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CrossSectionalMeasure interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The CrossSectionalMeasure interface.
    /// </summary>
    public interface ICrossSectionalMeasure : IComponent
    {
        #region Public Properties

        /// <summary>
        ///     Gets the code.
        /// </summary>
        string Code { get; }

        /// <summary>
        ///     Gets the measure dimension.
        /// </summary>
        string MeasureDimension { get; }

        #endregion
    }
}