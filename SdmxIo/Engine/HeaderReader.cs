// -----------------------------------------------------------------------
// <copyright file="HeaderReader.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxParseBase.
//     SdmxParseBase is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxParseBase is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxParseBase.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

namespace Estat.Sri.SdmxParseBase.Engine
{
    /// <summary>
    ///     This class provides the method to read a SDMX Header for a SDMX Message and output a <see cref="IHeader" />
    /// </summary>
    public class HeaderReader : Reader
    {
        /// <summary>
        ///     The stack of elements to parsed, used by xml parser.
        /// </summary>
        private readonly Stack<object> _elements = new Stack<object>();

        /// <summary>
        ///     The sdmx  message header object representation that is generated during the xml parsing
        /// </summary>
        private HeaderMutable _headerObject;

        /// <summary>
        ///     Current XmlLang scope
        /// </summary>
        private string _lang;

        /// <summary>
        ///     The current element text
        /// </summary>
        private string _text;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HeaderReader" /> class.
        /// </summary>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        /// <param name="schema">
        ///     The schema.
        /// </param>
        public HeaderReader(SdmxNamespaces namespaces, SdmxSchema schema)
            : base(namespaces, schema)
        {
        }

        /// <summary>
        ///     Parses from the XmlReader the Header element and the included elements and creates
        ///     from them a IHeader object. When the Header end element is reached it will return.
        /// </summary>
        /// <param name="reader">
        ///     The XmlReader to read the header from.
        /// </param>
        /// <returns>
        ///     The IHeader object containing the information read from the XmlReader
        /// </returns>
        /// <remarks>
        ///     It needs to be called after reading the MessageType element. e.g. Structure, CompactData e.t.c. i.e. the root
        ///     element
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> is <see langword="null" />.</exception>
        /// <exception cref="XmlException">An error occurred while parsing the XML. </exception>
        public IHeader Read(XmlReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            // initialise fields
            _elements.Clear();
            _headerObject = new HeaderMutable();
            _text = null;

            // initialise local variables
            object parent = null;

            bool completed = false;
            while (!completed && reader.Read())
            {
                // if it is not completed , read next node
                object localName;
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        {
                            bool isEmpty = reader.IsEmptyElement;
                            localName = reader.LocalName;
                            if (_elements.Count > 0)
                            {
                                parent = _elements.Peek();
                            }

                            Attributes.Clear();
                            for (int i = 0; i < reader.AttributeCount; i++)
                            {
                                // NOTE, reader moves to attribute
                                reader.MoveToAttribute(i);
                                Attributes.Add(reader.Name, reader.Value);
                            }

                            _lang = reader.XmlLang;
                            object current = HandleElement(parent, localName);
                            if (!isEmpty)
                            {
                                _elements.Push(current);
                            }

                            break;
                        }

                    case XmlNodeType.EndElement:
                        {
                            if (_elements.Count > 0)
                            {
                                _elements.Pop();
                                if (_text != null)
                                {
                                    parent = _elements.Peek();
                                    localName = reader.LocalName;
                                    HandleElementEnd(parent, localName);
                                }
                            }

                            _text = null;
                            break;
                        }

                    case XmlNodeType.Text:
                        _text = reader.Value;
                        break;
                }

                completed = _elements.Count == 0;
            }

            return _headerObject.ImmutableInstance;
        }

        /// <summary>
        ///     Create a PartyMutable object from the given attribute name,value table
        /// </summary>
        /// <returns>
        ///     A PartyMutable object with the attributes["id"] value
        /// </returns>
        private PartyMutable CreatePartyType()
        {
            var party = new PartyMutable();
            party.Id = Helper.Helper.TrySetFromAttribute(Attributes, AttributeNameTable.id, party.Id);
            return party;
        }

        /// <summary>
        ///     Handle the elements text for child elements of <paramref name="contact" />
        /// </summary>
        /// <param name="contact">
        ///     The contact parent.
        /// </param>
        /// <param name="localName">
        ///     The element tag local name.
        /// </param>
        /// <returns>
        ///     True if it was handled else false
        /// </returns>
        private bool HandleChildText(IContactMutableObject contact, object localName)
        {
            if (contact == null)
            {
                return false;
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.Name))
            {
                contact.AddName(new TextTypeWrapperMutableCore { Locale = _lang, Value = _text });
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Department))
            {
                contact.Departments.Add(new TextTypeWrapperMutableCore { Locale = _lang, Value = _text });
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Role))
            {
                contact.AddRole(new TextTypeWrapperMutableCore { Locale = _lang, Value = _text });
            }
            else
            {
                ElementNameTable element;
                if (Enum.TryParse(localName as string, out element))
                {
                    switch (element)
                    {
                        case ElementNameTable.Telephone:
                            contact.Telephone.Add(_text);
                            break;
                        case ElementNameTable.Fax:
                            contact.Fax.Add(_text);
                            break;
                        case ElementNameTable.X400:
                            contact.X400.Add(_text);
                            break;
                        case ElementNameTable.URI:
                            contact.Uri.Add(_text);
                            break;
                        case ElementNameTable.Email:
                            contact.Email.Add(_text);
                            break;
                    }
                }
            }

            return true;
        }

        /// <summary>
        ///     The method is called every time a new element is encountered during parsing
        /// </summary>
        /// <param name="parent">
        ///     The parent SDMX Model object from Common API namespace
        /// </param>
        /// <param name="localName">
        ///     The name of the element
        /// </param>
        /// <returns>
        ///     The handle element.
        /// </returns>
        private object HandleElement(object parent, object localName)
        {
            object current = null;
            if (NameTableCache.IsElement(localName, ElementNameTable.Receiver))
            {
                PartyMutable party = CreatePartyType();
                _headerObject.Receiver.Add(party);
                current = party;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Sender))
            {
                PartyMutable party = CreatePartyType();
                _headerObject.Sender = party;
                current = party;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Contact))
            {
                var party = parent as PartyMutable;
                IContactMutableObject c = new ContactMutableObjectCore(); // TODO: hack
                var contact = new ContactCore(c);
                if (party != null)
                {
                    party.Contacts.Add(contact);
                }

                current = contact;
            }

            return current;
        }

        /// <summary>
        ///     The method is called every time a closing element is encountered during parsing
        /// </summary>
        /// <param name="parent">
        ///     The parent SDMX Model object from Common API namespace
        /// </param>
        /// <param name="localName">
        ///     The name of the element
        /// </param>
        private void HandleElementEnd(object parent, object localName)
        {
            var partyType = parent as PartyMutable;
            if (partyType != null)
            {
                if (NameTableCache.IsElement(localName, ElementNameTable.Name))
                {
                    partyType.Name.Add(new TextTypeWrapperImpl(_lang, _text, null));

                    // TODO: check if sending null is correct
                }
            }
            else if (HandleChildText(parent as IContactMutableObject, localName))
            {
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.ID))
            {
                _headerObject.Id = _text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Test))
            {
                _headerObject.Test = XmlConvert.ToBoolean(_text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Truncated))
            {
                _headerObject.AdditionalAttribtues.Add("Truncated", _text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Name))
            {
                _headerObject.Name.Add(new TextTypeWrapperImpl(_lang, _text, null));
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Prepared))
            {
                _headerObject.Prepared = XmlConvert.ToDateTime(
                    _text, 
                    XmlDateTimeSerializationMode.RoundtripKind);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.KeyFamilyRef))
            {
                //// TODO in writer they are not used like this
                _headerObject.AdditionalAttribtues.Add(
                    NameTableCache.GetElementName(ElementNameTable.KeyFamilyRef), 
                    _text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.KeyFamilyAgency))
            {
                //// TODO in writer they are not used like this
                _headerObject.AdditionalAttribtues.Add(
                    NameTableCache.GetElementName(ElementNameTable.KeyFamilyAgency), 
                    _text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.DataSetAgency))
            {
                _headerObject.AdditionalAttribtues.Add(
                    NameTableCache.GetElementName(ElementNameTable.DataSetAgency), 
                    _text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.DataSetID))
            {
                _headerObject.DatasetId = _text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.DataSetAction))
            {
                DatasetActionEnumType action;
                if (Enum.TryParse(_text, out action))
                {
                    _headerObject.Action = DatasetAction.GetFromEnum(action);
                }
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Extracted))
            {
                _headerObject.Extracted = XmlConvert.ToDateTime(
                    _text, 
                    XmlDateTimeSerializationMode.RoundtripKind);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.ReportingBegin))
            {
                _headerObject.ReportingBegin = XmlConvert.ToDateTime(
                    _text, 
                    XmlDateTimeSerializationMode.RoundtripKind);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.ReportingEnd))
            {
                _headerObject.ReportingEnd = XmlConvert.ToDateTime(
                    _text, 
                    XmlDateTimeSerializationMode.RoundtripKind);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Source))
            {
                _headerObject.Source.Add(new TextTypeWrapperImpl(_lang, _text, null));
            }
        }

        /// <summary>
        ///     The header mutable.
        /// </summary>
        private class HeaderMutable : IHeader
        {
            /// <summary>
            ///     The _additional attributes.
            /// </summary>
            private readonly IDictionary<string, string> _additionalAttributes =
                new Dictionary<string, string>(StringComparer.Ordinal);

            /// <summary>
            ///     The _name.
            /// </summary>
            private readonly IList<ITextTypeWrapper> _name = new List<ITextTypeWrapper>();

            /// <summary>
            ///     The _receiver.
            /// </summary>
            private readonly List<IParty> _receiver = new List<IParty>();

            /// <summary>
            ///     The _source.
            /// </summary>
            private readonly IList<ITextTypeWrapper> _source = new List<ITextTypeWrapper>();

            /// <summary>
            ///     The _structure references.
            /// </summary>
            private readonly List<IDatasetStructureReference> _structureReferences =
                new List<IDatasetStructureReference>();

            /// <summary>
            ///     Gets or sets the action.
            /// </summary>
            public DatasetAction Action { get; set; }

            /// <summary>
            ///     Gets the additional attributes.
            /// </summary>
            public IDictionary<string, string> AdditionalAttribtues
            {
                get
                {
                    return _additionalAttributes;
                }
            }

            /// <summary>
            ///     Gets or sets the data provider reference.
            /// </summary>
            public IStructureReference DataProviderReference { get; set; }

            /// <summary>
            ///     Gets or sets the dataset id.
            /// </summary>
            public string DatasetId { get; set; }

            /// <summary>
            ///     Gets the embargo date.
            /// </summary>
            public DateTime? EmbargoDate
            {
                get
                {
                    return null;
                }
            }

            /// <summary>
            ///     Gets or sets the extracted.
            /// </summary>
            public DateTime? Extracted { get; set; }

            /// <summary>
            ///     Gets or sets the id.
            /// </summary>
            public string Id { get; set; }

            /// <summary>
            ///     Gets the immutable instance.
            /// </summary>
            /// <value>
            ///     The immutable instance.
            /// </value>
            public IHeader ImmutableInstance
            {
                get
                {
                    var receivers = (from party in _receiver
                                     let mutable = party as PartyMutable
                                     select mutable != null ? mutable.ImmutableInstance : party).ToArray();
                    var partyMutable = Sender as PartyMutable;
                    var sender = partyMutable != null
                                     ? partyMutable.ImmutableInstance
                                     : Sender;
                    return new HeaderImpl(
                        _additionalAttributes, 
                        _structureReferences, 
                        DataProviderReference, 
                        Action, 
                        Id, 
                        DatasetId, 
                        EmbargoDate, 
                        Extracted, 
                        Prepared, 
                        ReportingBegin, 
                        ReportingEnd, 
                        _name, 
                        _source, 
                        receivers, 
                        sender, 
                        Test);
                }
            }

            /// <summary>
            ///     Gets the name.
            /// </summary>
            public IList<ITextTypeWrapper> Name
            {
                get
                {
                    return _name;
                }
            }

            /// <summary>
            ///     Gets or sets the prepared.
            /// </summary>
            public DateTime? Prepared { get; set; }

            /// <summary>
            ///     Gets the receiver.
            /// </summary>
            public IList<IParty> Receiver
            {
                get
                {
                    return _receiver;
                }
            }

            /// <summary>
            ///     Gets or sets the reporting begin.
            /// </summary>
            public DateTime? ReportingBegin { get; set; }

            /// <summary>
            ///     Gets or sets the reporting end.
            /// </summary>
            public DateTime? ReportingEnd { get; set; }

            /// <summary>
            ///     Gets or sets the sender.
            /// </summary>
            public IParty Sender { get; set; }

            /// <summary>
            ///     Gets the source.
            /// </summary>
            public IList<ITextTypeWrapper> Source
            {
                get
                {
                    return _source;
                }
            }

            /// <summary>
            ///     Gets or sets a value indicating whether test.
            /// </summary>
            public bool Test { get; set; }

            /// <summary>
            ///     Gets the additional attributes.
            /// </summary>
            IDictionary<string, string> IHeader.AdditionalAttribtues
            {
                get
                {
                    return new Dictionary<string, string>(_additionalAttributes);
                }
            }

            /// <summary>
            ///     Gets the name.
            /// </summary>
            IList<ITextTypeWrapper> IHeader.Name
            {
                get
                {
                    return new List<ITextTypeWrapper>(_name);
                }
            }

            /// <summary>
            ///     Gets the receiver.
            /// </summary>
            IList<IParty> IHeader.Receiver
            {
                get
                {
                    return _receiver.ToArray();
                }
            }

            /// <summary>
            ///     Gets the source.
            /// </summary>
            IList<ITextTypeWrapper> IHeader.Source
            {
                get
                {
                    return new List<ITextTypeWrapper>(_source);
                }
            }

            /// <summary>
            ///     Gets the structures.
            /// </summary>
            IList<IDatasetStructureReference> IHeader.Structures
            {
                get
                {
                    return _structureReferences.ToArray();
                }
            }

            /// <summary>
            ///     Adds a name to the list of names
            /// </summary>
            /// <param name="name">The name.</param>
            public void AddName(ITextTypeWrapper name)
            {
                _name.Add(name);
            }

            /// <summary>
            ///     Adds a receiver to the list of receivers
            /// </summary>
            /// <param name="recevier">The receiver.</param>
            public void AddReciever(IParty recevier)
            {
                _receiver.Add(recevier);
            }

            /// <summary>
            ///     Adds a source to the list of sources
            /// </summary>
            /// <param name="source">The source.</param>
            public void AddSource(ITextTypeWrapper source)
            {
                _source.Add(source);
            }

            /// <summary>
            ///     Adds a dataset structure reference to the list
            /// </summary>
            /// <param name="datasetStructureReference">The dataset structure reference.</param>
            public void AddStructure(IDatasetStructureReference datasetStructureReference)
            {
                _structureReferences.Add(datasetStructureReference);
            }

            /// <summary>
            ///     The get additional attribute.
            /// </summary>
            /// <param name="headerField">
            ///     The header field.
            /// </param>
            /// <returns>
            ///     The <see cref="string" />.
            /// </returns>
            public string GetAdditionalAttribtue(string headerField)
            {
                string value;
                if (_additionalAttributes.TryGetValue(headerField, out value))
                {
                    return value;
                }

                return string.Empty;
            }

            /// <summary>
            ///     The get structure by id.
            /// </summary>
            /// <param name="structureId">
            ///     The structure id.
            /// </param>
            /// <returns>
            ///     The <see cref="IDatasetStructureReference" />.
            /// </returns>
            public IDatasetStructureReference GetStructureById(string structureId)
            {
                foreach (IDatasetStructureReference currentStructure in _structureReferences)
                {
                    if (currentStructure.Id.Equals(structureId))
                    {
                        return currentStructure;
                    }
                }

                return null;
            }

            /// <summary>
            ///     The has additional attribute.
            /// </summary>
            /// <param name="headerField">
            ///     The header field.
            /// </param>
            /// <returns>
            ///     The <see cref="bool" />.
            /// </returns>
            public bool HasAdditionalAttribute(string headerField)
            {
                return _additionalAttributes.ContainsKey(headerField);
            }
        }

        /// <summary>
        ///     The party mutable.
        /// </summary>
        private class PartyMutable : IParty
        {
            /// <summary>
            ///     The _contacts.
            /// </summary>
            private readonly List<IContact> _contacts = new List<IContact>();

            /// <summary>
            ///     The _name.
            /// </summary>
            private readonly IList<ITextTypeWrapper> _name = new List<ITextTypeWrapper>();

            /// <summary>
            ///     The _id.
            /// </summary>
            private string _id;

            /// <summary>
            ///     Gets the contacts.
            /// </summary>
            public IList<IContact> Contacts
            {
                get
                {
                    return _contacts;
                }
            }

            /// <summary>
            ///     Gets or sets the id.
            /// </summary>
            public string Id
            {
                get
                {
                    return _id;
                }

                set
                {
                    _id = value;
                }
            }

            /// <summary>
            ///     Gets the immutable instance.
            /// </summary>
            /// <value>
            ///     The immutable instance.
            /// </value>
            public IParty ImmutableInstance
            {
                get
                {
                    return new PartyCore(_name, _id, _contacts, null);
                }
            }

            /// <summary>
            ///     Gets the name.
            /// </summary>
            public IList<ITextTypeWrapper> Name
            {
                get
                {
                    return _name;
                }
            }

            /// <summary>
            ///     Gets the time zone.
            /// </summary>
            public string TimeZone
            {
                get
                {
                    return null;
                }
            }

            /// <summary>
            ///     Gets the contacts.
            /// </summary>
            IList<IContact> IParty.Contacts
            {
                get
                {
                    return _contacts.ToArray();
                }
            }

            /// <summary>
            ///     Gets the name.
            /// </summary>
            IList<ITextTypeWrapper> IParty.Name
            {
                get
                {
                    return new List<ITextTypeWrapper>(_name);
                }
            }
        }
    }
}