// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxObjectsInfo.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The SdmxObjectsInfo interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The SdmxObjectsInfo interface.
    /// </summary>
    public interface ISdmxObjectsInfo
    {
        #region Public Properties

        /// <summary>
        ///     Gets the list of agency metadata belonging to the Objects info
        /// </summary>
        /// <value> </value>
        IList<IAgencyMetadata> AgencyMetadata { get; }

        /// <summary>
        ///     Gets the number maintainables.
        /// </summary>
        int NumberMaintainables { get; }

        #endregion
    }
}