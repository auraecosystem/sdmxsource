// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComputationMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ComputationMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ComputationMutableObject interface.
    /// </summary>
    public interface IComputationMutableObject : IAnnotableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the description.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Descriptions { get; set; }

        /// <summary>
        ///     Gets or sets the local id.
        /// </summary>
        string LocalId { get; set; }

        /// <summary>
        ///     Gets or sets the software language.
        /// </summary>
        string SoftwareLanguage { get; set; }

        /// <summary>
        ///     Gets or sets the software package.
        /// </summary>
        string SoftwarePackage { get; set; }

        /// <summary>
        ///     Gets or sets the software version.
        /// </summary>
        string SoftwareVersion { get; set; }

        #endregion
    }
}