// -----------------------------------------------------------------------
// <copyright file="ContactMutableObjectCore.cs" company="EUROSTAT">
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
    ///     TODO: Update summary.
    /// </summary>
    public class ContactMutableObjectCore : MutableCore, IContactMutableObject
    {
        private readonly IList<ITextTypeWrapperMutableObject> _departments = new List<ITextTypeWrapperMutableObject>();

        private readonly IList<string> _email = new List<string>();

        private readonly IList<string> _fax = new List<string>();

        private readonly IList<ITextTypeWrapperMutableObject> _names = new List<ITextTypeWrapperMutableObject>();

        private readonly IList<ITextTypeWrapperMutableObject> _roles = new List<ITextTypeWrapperMutableObject>();

        private readonly IList<string> _telephone = new List<string>();

        private readonly IList<string> _uri = new List<string>();

        private readonly IList<string> _x400 = new List<string>();

        private string _id;

        public ContactMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Contact))
        {
        }

        public ContactMutableObjectCore(IContact contact)
            : base(contact)
        {
            this._id = contact.Id;

            CopyTextTypes(contact.Name, this._names);
            CopyTextTypes(contact.Role, this._roles);
            CopyTextTypes(contact.Departments, this._departments);
            this._email = new List<string>(contact.Email);
            this._fax = new List<string>(contact.Fax);
            this._telephone = new List<string>(contact.Telephone);
            this._uri = new List<string>(contact.Uri);
            this._x400 = new List<string>(contact.X400);
        }

        public IList<ITextTypeWrapperMutableObject> Departments
        {
            get
            {
                return this._departments;
            }
        }

        public IList<string> Email
        {
            get
            {
                return this._email;
            }
        }

        public IList<string> Fax
        {
            get
            {
                return this._fax;
            }
        }

        public string Id
        {
            get
            {
                return this._id;
            }

            set
            {
                this._id = value;
            }
        }

        public virtual IList<ITextTypeWrapperMutableObject> Names
        {
            get
            {
                return this._names;
            }
        }

        public virtual IList<ITextTypeWrapperMutableObject> Roles
        {
            get
            {
                return this._roles;
            }
        }

        public IList<string> Telephone
        {
            get
            {
                return this._telephone;
            }
        }

        public IList<string> Uri
        {
            get
            {
                return this._uri;
            }
        }

        public IList<string> X400
        {
            get
            {
                return this._x400;
            }
        }

        public void AddDepartment(ITextTypeWrapperMutableObject dept)
        {
            this._departments.Add(dept);
        }

        public void AddEmail(string email)
        {
            this._email.Add(email);
        }

        public void AddFax(string fax)
        {
            this._fax.Add(fax);
        }

        public void AddName(ITextTypeWrapperMutableObject name)
        {
            this._names.Add(name);
        }

        public void AddRole(ITextTypeWrapperMutableObject role)
        {
            this._roles.Add(role);
        }

        public void AddTelephone(string telephone)
        {
            this._telephone.Add(telephone);
        }

        public void AddUri(string uri)
        {
            this._uri.Add(uri);
        }

        public void AddX400(string x400)
        {
            this._x400.Add(x400);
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
    }
}