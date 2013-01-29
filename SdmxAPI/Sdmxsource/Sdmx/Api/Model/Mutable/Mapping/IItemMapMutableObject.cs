// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ItemMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ItemMapMutableObject interface.
    /// </summary>
    public interface IItemMapMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the source id.
        /// </summary>
        string SourceId { get; set; }

        /// <summary>
        ///     Gets or sets the target id.
        /// </summary>
        string TargetId { get; set; }

        #endregion
    }
}