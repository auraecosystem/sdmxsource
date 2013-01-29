// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRegistrationInformation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains a container to tie a registraion to an action
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Contains a container to tie a registraion to an action
    /// </summary>
    public interface IRegistrationInformation
    {
        #region Public Properties

        /// <summary>
        ///     Gets the registration for this container
        /// </summary>
        /// <value> </value>
        IRegistrationObject Registration { get; }

        /// <summary>
        ///     Gets the Registration actions
        /// </summary>
        /// <value> </value>
        DatasetAction RegistrationAction { get; }

        #endregion
    }
}