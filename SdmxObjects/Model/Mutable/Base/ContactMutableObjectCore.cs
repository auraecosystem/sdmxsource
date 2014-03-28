// -----------------------------------------------------------------------
// <copyright file="ContactMutableObjectCore.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///   TODO: Update summary.
    /// </summary>
    public class ContactMutableObjectCore : MutableCore, IContactMutableObject
    {
        private String id;

        private IList<ITextTypeWrapperMutableObject> names = new List<ITextTypeWrapperMutableObject>();

        private IList<ITextTypeWrapperMutableObject> roles = new List<ITextTypeWrapperMutableObject>();

        private IList<ITextTypeWrapperMutableObject> departments = new List<ITextTypeWrapperMutableObject>();

        private IList<string> email = new List<string>();

        private IList<string> fax = new List<string>();

        private IList<string> telephone = new List<string>();

        private IList<string> uri = new List<string>();

        private IList<string> x400 = new List<string>();

        public ContactMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Contact))
        {
        }

        public ContactMutableObjectCore(IContact contact)
            : base(contact)
        {
            this.id = contact.Id;

            CopyTextTypes(contact.Name, names);
            CopyTextTypes(contact.Role, roles);
            CopyTextTypes(contact.Departments, departments);
            this.email = new List<string>(contact.Email);
            this.fax = new List<string>(contact.Fax);
            this.telephone = new List<string>(contact.Telephone);
            this.uri = new List<string>(contact.Uri);
            this.x400 = new List<string>(contact.X400);
        }

        private void CopyTextTypes(IList<ITextTypeWrapper> textType, IList<ITextTypeWrapperMutableObject> copyTo)
        {
            if (textType != null)
            {
                foreach (ITextTypeWrapper currentTextType in textType)
                {
                    copyTo.Add(new TextTypeWrapperMutableCore(currentTextType));
                }
            }
        }

        #region Implementation of IContactMutableObject

        public string Id
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
            }
        }

        public virtual  IList<ITextTypeWrapperMutableObject> Names
        {
            get
            {
                return names;
            }
            set
            {
                names = value;
            }
        }

        public void AddName(ITextTypeWrapperMutableObject name)
        {
            if (this.names == null)
            {
                this.names = new List<ITextTypeWrapperMutableObject>();
            }
            this.names.Add(name);
        }

        public virtual IList<ITextTypeWrapperMutableObject> Roles
        {
            get
            {
                return roles;
            }
            set
            {
                roles = value;
            }
        }

        public void AddRole(ITextTypeWrapperMutableObject role)
        {
            if (this.roles == null)
            {
                this.roles = new List<ITextTypeWrapperMutableObject>();
            }
            this.roles.Add(role);
        }

        public IList<ITextTypeWrapperMutableObject> Departments
        {
            get
            {
                return departments;
            }
            set
            {
                departments = value;
            }
        }

        public void AddDepartment(ITextTypeWrapperMutableObject dept)
        {
            if (this.departments == null)
            {
                this.departments = new List<ITextTypeWrapperMutableObject>();
            }
            this.departments.Add(dept);
        }

        public IList<string> Email
        {
            get
            {
                return email;
            }
            set
            {
                email = value;
            }
        }

        public void AddEmail(string email)
        {
            if (this.email == null)
            {
                this.email = new List<string>();
            }
            this.email.Add(email);
        }

        public IList<string> Fax
        {
            get
            {
                return fax;
            }
            set
            {
                fax = value;
            }
        }

        public void AddFax(string fax)
        {
            if (this.fax == null)
            {
                this.fax = new List<string>();
            }
            this.fax.Add(fax);
        }

        public IList<string> Telephone
        {
            get
            {
                return telephone;
            }
            set
            {
                telephone = value;
            }
        }

        public void AddTelephone(string telephone)
        {
            if (this.telephone == null)
            {
                this.telephone = new List<string>();
            }
            this.telephone.Add(telephone);
        }

        public IList<string> Uri
        {
            get
            {
                return uri;
            }
            set
            {
                uri = value;
            }
        }

        public void AddUri(string uri)
        {
            if (this.uri == null)
            {
                this.uri = new List<string>();
            }
            this.uri.Add(uri);
        }

        public IList<string> X400
        {
            get
            {
                return x400;
            }
            set
            {
                x400 = value;
            }
        }

        public void AddX400(string x400)
        {
            if (this.x400 == null)
            {
                this.x400 = new List<string>();
            }
            this.x400.Add(x400);
        }

        #endregion
    }
}
