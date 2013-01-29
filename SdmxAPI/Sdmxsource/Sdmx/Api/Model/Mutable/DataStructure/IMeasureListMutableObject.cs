// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMeasureListMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MeasureListMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The MeasureListMutableObject interface.
    /// </summary>
    public interface IMeasureListMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the primary measure.
        /// </summary>
        IPrimaryMeasureMutableObject PrimaryMeasure { get; set; }

        #endregion
    }
}