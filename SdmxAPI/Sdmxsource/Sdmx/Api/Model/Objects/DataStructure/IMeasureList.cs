// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMeasureList.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Measure List
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Measure List
    /// </summary>
    public interface IMeasureList : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the primary measure, this can not be null
        /// </summary>
        /// <value> </value>
        IPrimaryMeasure PrimaryMeasure { get; }

        #endregion
    }
}