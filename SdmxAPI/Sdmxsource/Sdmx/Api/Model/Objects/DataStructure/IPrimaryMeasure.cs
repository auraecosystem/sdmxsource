// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IPrimaryMeasure.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   IPrimaryMeasure defines the structure of the primary measure, which is the concept that
//   is the phenomenon to be measured in a data set. In a data set the instance of the measure is often called the observation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     IPrimaryMeasure defines the structure of the primary measure, which is the concept that
    ///     is the phenomenon to be measured in a data set. In a data set the instance of the measure is often called the observation.
    /// </summary>
    public interface IPrimaryMeasure : IComponent
    {
    }
}