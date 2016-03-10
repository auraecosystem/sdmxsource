// -----------------------------------------------------------------------
// <copyright file="IOrganisationMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System.Collections.Generic;

    /// <summary>
    ///     The OrganisationMutableObject interface.
    /// </summary>
    public interface IOrganisationMutableObject : IItemMutableObject
    {
        /**
 * Returns all the contacts for this organisation, this might reutrn null
 * @return
 */

        /// <summary>
        ///     Gets all the contacts for this organisation, this might return empty collection.
        /// </summary>
        IList<IContactMutableObject> Contacts { get; }

        /**
         * Add a new contact to the list
         * @param contact
         */

        /// <summary>
        ///     Add a new contact to the list
        /// </summary>
        /// <param name="contact">The contact.</param>
        void AddContact(IContactMutableObject contact);
    }
}