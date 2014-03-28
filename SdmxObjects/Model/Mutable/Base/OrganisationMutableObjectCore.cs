// -----------------------------------------------------------------------
// <copyright file="OrganisationMutableObjectCore.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///   TODO: Update summary.
    /// </summary>
    public abstract class OrganisationMutableObjectCore : ItemMutableCore, IOrganisationMutableObject
    {
        private IList<IContactMutableObject> contacts = new List<IContactMutableObject>();

        protected OrganisationMutableObjectCore(IOrganisation organisation)
            : base(organisation)
        {
            foreach(IContact contact in organisation.Contacts) 
            {
			    AddContact(new ContactMutableObjectCore(contact));
		    }
        }

        protected OrganisationMutableObjectCore(SdmxStructureType structureType)
            : base(structureType)
        {
        }

        public IList<IContactMutableObject> Contacts
        {
            get
            {
                return this.contacts;
            }

            set
            {
                this.contacts = value;
            }
        }

        public void AddContact(IContactMutableObject contact)
        {
            if (contacts == null)
            {
                contacts = new List<IContactMutableObject>();
            }
            contacts.Add(contact);
        }
    }
}
