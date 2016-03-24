// -----------------------------------------------------------------------
// <copyright file="StructureHeaderXmlBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType;

    /// <summary>
    ///     The structure header xml bean builder.
    /// </summary>
    public class StructureHeaderXmlBuilder : IBuilder<HeaderType, IHeader>
    {
        /// <summary>
        ///     The unknown id.
        /// </summary>
        private const string UnknownId = "unknown";

        /// <summary>
        ///     Build <see cref="HeaderType" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="HeaderType" /> from <paramref name="buildFrom" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="buildFrom"/> is <see langword="null" />.</exception>
        public virtual HeaderType Build(IHeader buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            var headerType = new HeaderType();
            string value = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(value))
            {
                headerType.ID = buildFrom.Id;
            }

            headerType.Test = buildFrom.Test;

            if (buildFrom.Action != null)
            {
                switch (buildFrom.Action.EnumType)
                {
                    case DatasetActionEnumType.Append:
                        headerType.DataSetAction = ActionTypeConstants.Append;
                        break;
                    case DatasetActionEnumType.Replace:
                        headerType.DataSetAction = ActionTypeConstants.Replace;
                        break;
                    case DatasetActionEnumType.Delete:
                        headerType.DataSetAction = ActionTypeConstants.Delete;
                        break;
                    case DatasetActionEnumType.Information:
                        headerType.DataSetAction = ActionTypeConstants.Information;
                        break;
                }
            }

            ProcessTextTypes(buildFrom.Name, headerType.Name);

            ProcessTextTypes(buildFrom.Source, headerType.Source);

            // ALL DATE RELATED INFO
            if (buildFrom.Extracted != null)
            {
                headerType.Extracted = buildFrom.Extracted.Value;
            }

            if (buildFrom.Prepared != null)
            {
                headerType.Prepared = buildFrom.Prepared.Value;
            }

            if (buildFrom.ReportingBegin != null)
            {
                headerType.ReportingBegin = buildFrom.ReportingBegin.Value;
            }

            if (buildFrom.ReportingEnd != null)
            {
                headerType.ReportingEnd = buildFrom.ReportingEnd.Value;
            }

            // SENDER
            BuildParties(buildFrom.Sender, headerType.Sender);

            // RECEIVER
            if (buildFrom.Receiver != null)
            {
                /* foreach */
                foreach (IParty receiver in buildFrom.Receiver)
                {
                    BuildParties(receiver, headerType.Receiver);
                }
            }

            if (!ObjectUtil.ValidCollection(headerType.Receiver))
            {
                var receiver = new PartyType();
                headerType.Receiver.Add(receiver);
                receiver.id = UnknownId;
            }

            return headerType;
        }

        /// <summary>
        ///     Build contacts.
        /// </summary>
        /// <param name="contactType">
        ///     The contact type.
        /// </param>
        /// <param name="contact">
        ///     The contact.
        /// </param>
        private static void BuildContact(ContactType contactType, IContact contact)
        {
            // Please check the XSD not the Java version for the correct order.
            // The order in .NET must be the same as in the XSD. 
            ProcessTextTypes(contact.Name, contactType.Name);
            ProcessTextTypes(contact.Departments, contactType.Department);
            ProcessTextTypes(contact.Role, contactType.Role);

            if (contact.Email != null)
            {
                contactType.Email.AddAll(contact.Email);
            }

            if (contact.Fax != null)
            {
                contactType.Fax.AddAll(contact.Fax);
            }

            if (contact.Telephone != null)
            {
                contactType.Telephone.AddAll(contact.Telephone);
            }

            if (contact.Uri != null)
            {
                /* foreach */
                foreach (string uriString in contact.Uri)
                {
                    // Please check GIT log before reverting changes that were fixes.
                    var uriBuilder = new UriBuilder(uriString);
                    contactType.URI.Add(uriBuilder.Uri);
                }
            }

            if (contact.X400 != null)
            {
                contactType.X400.AddAll(contact.X400);
            }
        }

        /// <summary>
        ///     Build <paramref name="partyTypes" /> from <paramref name="party" />
        /// </summary>
        /// <param name="party">
        ///     The party.
        /// </param>
        /// <param name="partyTypes">
        ///     The party types (XSD generated code).
        /// </param>
        private static void BuildParties(IParty party, ICollection<PartyType> partyTypes)
        {
            if (party != null)
            {
                var partyType = new PartyType();
                partyTypes.Add(partyType);
                string value = party.Id;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    partyType.id = party.Id;
                }

                ProcessTextTypes(party.Name, partyType.Name);

                // CONTACT INFO
                foreach (IContact contact in party.Contacts)
                {
                    var contactType = new ContactType();
                    partyType.Contact.Add(contactType);
                    BuildContact(contactType, contact);
                }
            }
        }

        /// <summary>
        ///     Process text types from <paramref name="items" /> to <paramref name="textTypes" />
        /// </summary>
        /// <param name="items">
        ///     The items.
        /// </param>
        /// <param name="textTypes">
        ///     The text types.
        /// </param>
        private static void ProcessTextTypes(IEnumerable<ITextTypeWrapper> items, ICollection<TextType> textTypes)
        {
            if (items != null)
            {
                /* foreach */
                foreach (ITextTypeWrapper itm in items)
                {
                    var name = new TextType();
                    textTypes.Add(name);
                    name.lang = itm.Locale;
                    name.TypedValue = itm.Value;
                }
            }
        }
    }
}