// -----------------------------------------------------------------------
// <copyright file="IRegistrationRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the retrieval of registrations by using simple structures that directly reference a registration
    /// </summary>
    public interface IRegistrationRetrievalManager
    {
        /// <summary>
        ///     Gets all the registrations.  Gets an empty set if no registrations exist.
        /// </summary>
        /// <value> </value>
        ISet<IRegistrationObject> AllRegistrations { get; }

        /// <summary>
        /// Gets the registration that matches the maintainable reference.  Gets null if no registrations match the criteria.
        /// </summary>
        /// <param name="xref">The reference.</param>
        /// <returns>
        /// The <see cref="IRegistrationObject" /> .
        /// </returns>
        /// <exception cref="System.ArgumentException">if more then one match is found for the reference (this is only possible if the reference does not uniquely
        /// identify a registration, this is only possible if the reference does not have all three parameters populated
        /// (agencyId, id and version)</exception>
        IRegistrationObject GetRegistration(IMaintainableRefObject xref);

        /// <summary>
        ///     Gets all the registrations that match the maintainable reference.
        ///     Gets an empty set if no registrations exist that match the criteria.
        /// </summary>
        /// <param name="xref"> The reference object. </param>
        /// <returns> A set containing the registration objects.</returns>
        ISet<IRegistrationObject> GetRegistrations(IMaintainableRefObject xref);

        /// <summary>
        ///     Gets all the registrations against the provision references
        ///     <p />
        ///     The structure reference can either be referencing a Provision structure, a Data or MetadataFlow, or a DataProvider.
        /// </summary>
        /// <param name="structureRef">
        ///     The provision references.
        /// </param>
        /// <returns>  A set containing the registration objects.</returns>
        ISet<IRegistrationObject> GetRegistrations(IStructureReference structureRef);

        /// <summary>
        ///     Gets all the registrations against the provision
        /// </summary>
        /// <param name="provision">
        ///     - the provision to return the registration for
        /// </param>
        /// <returns>
        ///     A set containing the registration objects.
        /// </returns>
        ISet<IRegistrationObject> GetRegistrations(IProvisionAgreementObject provision);
    }
}