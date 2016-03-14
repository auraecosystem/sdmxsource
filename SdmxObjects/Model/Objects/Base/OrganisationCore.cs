// -----------------------------------------------------------------------
// <copyright file="OrganisationCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    using ContactType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.ContactType;
    using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType;

    /// <summary>
    /// OrganisationCore class
    /// </summary>
    /// <typeparam name="TItem">The type of the item.</typeparam>
    /// <seealso cref="Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base.ItemCore" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Objects.Base.IOrganisation" />
    public class OrganisationCore<TItem> : ItemCore, IOrganisation
        where TItem : IItemObject
    {
        /// <summary>
        /// The contacts
        /// </summary>
        private readonly List<IContact> contacts = new List<IContact>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationCore{TItem}"/> class.
        /// </summary>
        /// <param name="organisationMutableObject">The organisation mutable object.</param>
        /// <param name="parent">The parent.</param>
        public OrganisationCore(IOrganisationMutableObject organisationMutableObject, IItemSchemeObject<TItem> parent)
            : base(organisationMutableObject, parent)
        {
            foreach (IContactMutableObject currentContact in organisationMutableObject.Contacts)
            {
                this.contacts.Add(new ContactCore(currentContact, this));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationCore{TItem}"/> class.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="structureType">Type of the structure.</param>
        /// <param name="parent">The parent.</param>
        public OrganisationCore(OrganisationType type, SdmxStructureType structureType, IItemSchemeObject<TItem> parent)
            : base(type, structureType, parent)
        {
            foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.ContactType contact in type.Contact)
            {
                this.contacts.Add(new ContactCore(contact, this));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationCore{TItem}"/> class.
        /// </summary>
        /// <param name="createdFrom">The created from.</param>
        /// <param name="structureType">Type of the structure.</param>
        /// <param name="contact">The contact.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="uri">The URI.</param>
        /// <param name="name">The name.</param>
        /// <param name="description">The description.</param>
        /// <param name="annotationsType">Type of the annotations.</param>
        /// <param name="parent">The parent.</param>
        public OrganisationCore(
            IXmlSerializable createdFrom, 
            SdmxStructureType structureType, 
            ContactType contact, 
            string id, 
            Uri uri, 
            IList<TextType> name, 
            IList<TextType> description, 
            AnnotationsType annotationsType, 
            IIdentifiableObject parent)
            : base(createdFrom, structureType, id, uri, name, description, annotationsType, parent)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationCore{TItem}"/> class.
        /// </summary>
        /// <param name="createdFrom">The created from.</param>
        /// <param name="structureType">Type of the structure.</param>
        /// <param name="contact">The contact.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="uri">The URI.</param>
        /// <param name="name">The name.</param>
        /// <param name="description">The description.</param>
        /// <param name="annotationsType">Type of the annotations.</param>
        /// <param name="parent">The parent.</param>
        public OrganisationCore(
            IXmlSerializable createdFrom, 
            SdmxStructureType structureType, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.ContactType contact, 
            string id, 
            Uri uri, 
            IList<Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType> name, 
            IList<Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType> description, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.AnnotationsType annotationsType, 
            IIdentifiableObject parent)
            : base(createdFrom, structureType, id, uri, name, description, annotationsType, parent)
        {
        }

        /// <summary>
        /// Gets a list of contacts for the organisation
        /// </summary>
        public IList<IContact> Contacts
        {
            get
            {
                return new List<IContact>(contacts);
            }
        }

        /// <summary>
        /// Deeps the equals internal.
        /// </summary>
        /// <param name="organisation">The organisation.</param>
        /// <param name="includeFinalProperties">if set to <c>true</c> [include final properties].</param>
        /// <returns>The internal equal</returns>
        public bool DeepEqualsInternal(IOrganisation organisation, bool includeFinalProperties)
        {
            if (!this.Equivalent(this.contacts, organisation.Contacts, includeFinalProperties))
            {
                return false;
            }

            return this.DeepEqualsNameable(organisation, includeFinalProperties);
        }

        /// <summary>
        /// The get composites internal.
        /// </summary>
        /// <returns>
        /// The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(contacts, composites);
            return composites;
        }
    }
}