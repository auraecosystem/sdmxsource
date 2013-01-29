// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMaintainableRefObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MaintainableRefObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference
{
    /// <summary>
    ///     The MaintainableRefObject interface.
    /// </summary>
    public interface IMaintainableRefObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the maintainable id attribute
        /// </summary>
        /// <value> </value>
        string AgencyId { get; }

        /// <summary>
        ///     Gets the maintainable id attribtute
        /// </summary>
        /// <value> </value>
        string MaintainableId { get; }

        /// <summary>
        ///     Gets the version attribute
        /// </summary>
        /// <value> </value>
        string Version { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Gets a value indicating whether the there is an agency Id set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasAgencyId();

        /// <summary>
        ///     Gets a value indicating whether the there is a maintainable id set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasMaintainableId();

        /// <summary>
        ///     Gets a value indicating whether the there is a value for version set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasVersion();

        #endregion
    }
}