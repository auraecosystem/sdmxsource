// -----------------------------------------------------------------------
// <copyright file="ISdmxMutableRegistrationPersistenceManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist.Mutable
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;

    #endregion

    /// <summary>
    ///     Manages the persistence of registrations - this interface deals with mutable sdmxObjects, so extra validation is
    ///     performed to
    ///     ensure the mutable @object conforms to the SDMX rules
    /// </summary>
    public interface ISdmxMutableRegistrationPersistenceManager
    {
        /// <summary>
        /// Deletes a registration with the same urn of the passed in Registrations - if any registrations could not be found
        /// then an error will NOT be issued, the
        /// registration will be ignored
        /// </summary>
        /// <param name="registration">The registration object.</param>
        void DeleteRegistration(IRegistrationMutableObject registration);

        /// <summary>
        ///     Replaces any registrations against the provisions that the registrations specify
        /// </summary>
        /// <param name="registration"> The registration object. </param>
        void ReplaceRegistration(IRegistrationMutableObject registration);

        /// <summary>
        ///     Stores the registration and returns a copy of the stored instance, in mutable form
        /// </summary>
        /// <param name="registrationMutableObject">The registration object. </param>
        /// <returns>
        ///     The <see cref="IRegistrationMutableObject" /> .
        /// </returns>
        IRegistrationMutableObject SaveRegistration(IRegistrationMutableObject registrationMutableObject);
    }
}