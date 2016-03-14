// -----------------------------------------------------------------------
// <copyright file="OrganisationMutableObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///  The organisation mutable object
    /// </summary>
    public abstract class OrganisationMutableObjectCore : ItemMutableCore, IOrganisationMutableObject
    {
        /// <summary>
        /// The _contacts
        /// </summary>
        private readonly IList<IContactMutableObject> _contacts = new List<IContactMutableObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationMutableObjectCore" /> class.
        /// </summary>
        /// <param name="organisation">The organisation.</param>
        protected OrganisationMutableObjectCore(IOrganisation organisation)
            : base(organisation)
        {
            foreach (IContact contact in organisation.Contacts)
            {
                AddContact(new ContactMutableObjectCore(contact));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationMutableObjectCore"/> class.
        /// </summary>
        /// <param name="structureType">The structure type.</param>
        protected OrganisationMutableObjectCore(SdmxStructureType structureType)
            : base(structureType)
        {
        }

        /// <summary>
        /// Gets all the contacts for this organisation, this might return empty collection.
        /// </summary>
        public IList<IContactMutableObject> Contacts
        {
            get
            {
                return this._contacts;
            }
        }

        /// <summary>
        /// Add a new contact to the list
        /// </summary>
        /// <param name="contact">The contact.</param>
        public void AddContact(IContactMutableObject contact)
        {
            this._contacts.Add(contact);
        }
    }
}