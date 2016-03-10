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
    ///     TODO: Update summary.
    /// </summary>
    public class OrganisationCore<TItem> : ItemCore, IOrganisation
        where TItem : IItemObject
    {
        private readonly List<IContact> contacts = new List<IContact>();

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE BEANS			 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public OrganisationCore(IOrganisationMutableObject organisationMutableObject, IItemSchemeObject<TItem> parent)
            : base(organisationMutableObject, parent)
        {
            foreach (IContactMutableObject currentContact in organisationMutableObject.Contacts)
            {
                this.contacts.Add(new ContactCore(currentContact, this));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA				 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public OrganisationCore(OrganisationType type, SdmxStructureType structureType, IItemSchemeObject<TItem> parent)
            : base(type, structureType, parent)
        {
            foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.ContactType contact in type.Contact)
            {
                this.contacts.Add(new ContactCore(contact, this));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA				 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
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

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA				 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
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

        public IList<IContact> Contacts
        {
            get
            {
                return new List<IContact>(contacts);
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="organisation"></param>
        /// <param name="includeFinalProperties"></param>
        /// <returns></returns>
        public bool DeepEqualsInternal(IOrganisation organisation, bool includeFinalProperties)
        {
            if (!this.Equivalent(this.contacts, organisation.Contacts, includeFinalProperties))
            {
                return false;
            }

            return this.DeepEqualsNameable(organisation, includeFinalProperties);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES				 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(contacts, composites);
            return composites;
        }
    }
}