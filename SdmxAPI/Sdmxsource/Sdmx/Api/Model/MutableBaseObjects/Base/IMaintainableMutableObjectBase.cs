// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMaintainableMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Maintainable Object is one that is maintainable by a maintenance agency
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    /// <summary>
    ///     A Maintainable Object is one that is maintainable by a maintenance agency
    /// </summary>
    public interface IMaintainableMutableObjectBase : INameableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the agency id of the agency maintaining this object
        /// </summary>
        /// <returns> </returns>
        string AgencyId { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this maintainable is final
        /// </summary>
        /// <returns> </returns>
        bool IsFinal { get; set; }

        /// <summary>
        ///     Gets or sets the version of this maintainable object
        /// </summary>
        /// <returns> </returns>
        string Version { get; set; }

        #endregion
    }
}