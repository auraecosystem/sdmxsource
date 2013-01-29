// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRegistrationPersistenceManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the persistence of registrations
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the persistence of registrations
    /// </summary>
    public interface IRegistrationPersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Deletes a registration with the same urn of the passed in Registrations - if any registrations could not be found then an error will NOT be issued, the
        ///     registration will be ignored
        /// </summary>
        /// <param name="registration">The registration. </param>
        void DeleteRegistration(IRegistrationObject registration);

        /// <summary>
        /// Persists the Registration, treated as DatasetAction.REPLACE
        ///     <p/>
        ///     REPLACE action will replace any registration that matches the URN of the passed in Registration
        /// </summary>
        /// <param name="registration">The registration. </param>
        void ReplaceRegistration(IRegistrationObject registration);

        /// <summary>
        /// Persists the Registration, treated as DatasetAction.APPEND
        ///     <p/>
        ///     Will not overwrite a Registration if one already exists with the same URN
        /// </summary>
        /// <param name="registration">The registration.  </param>
        void SaveRegistration(IRegistrationObject registration);

        #endregion
    }
}