// -----------------------------------------------------------------------
// <copyright file="OrganisationXmlAssembler.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class OrganisationXmlAssembler : AbstractAssembler, IAssembler<Organisation, IOrganisation>
    {
        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public virtual void Assemble(Organisation assembleInto, IOrganisation assembleFrom)
        {
            foreach (IContact currentContact in assembleFrom.Contacts)
            {
                var contact = new ContactType();
                assembleInto.Contact.Add(contact);

                if (ObjectUtil.ValidString(currentContact.Id))
                {
                    contact.id = currentContact.Id;
                }

                if (ObjectUtil.ValidCollection(currentContact.Departments))
                {
                    contact.Department = GetTextType(currentContact.Departments);
                }

                if (ObjectUtil.ValidCollection(currentContact.Name))
                {
                    if (contact.Name == null)
                    {
                        contact.Name = new List<Name>();
                    }

                    foreach (var name in currentContact.Name)
                    {
                        contact.Name.Add(new Name { TypedValue = name.Value, lang = name.Locale });
                    }
                }

                if (ObjectUtil.ValidCollection(currentContact.Role))
                {
                    contact.Role = GetTextType(currentContact.Role);
                }

                if (ObjectUtil.ValidCollection(currentContact.Telephone))
                {
                    contact.Telephone.AddAll(currentContact.Telephone);
                }

                if (ObjectUtil.ValidCollection(currentContact.Fax))
                {
                    contact.Fax.AddAll(currentContact.Fax);
                }

                if (ObjectUtil.ValidCollection(currentContact.Email))
                {
                    contact.Email.AddAll(currentContact.Email);
                }

                if (ObjectUtil.ValidCollection(currentContact.Uri))
                {
                    if (contact.URI == null)
                    {
                        contact.URI = new List<Uri>();
                    }

                    foreach (string uri in currentContact.Uri)
                    {
                        contact.URI.Add(new Uri(uri, UriKind.RelativeOrAbsolute)); // TODO: exception
                    }
                }

                if (ObjectUtil.ValidCollection(currentContact.X400))
                {
                    contact.X400.AddAll(currentContact.X400);
                }
            }
        }
    }
}