// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICrossSectionalMeasureMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CrossSectionalMeasureMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CrossSectionalMeasureMutableObject interface.
    /// </summary>
    public interface ICrossSectionalMeasureMutableObject : IComponentMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the code.
        /// </summary>
        string Code { get; set; }

        /// <summary>
        ///     Gets or sets the measure dimension.
        /// </summary>
        string MeasureDimension { get; set; }

        #endregion
    }
}