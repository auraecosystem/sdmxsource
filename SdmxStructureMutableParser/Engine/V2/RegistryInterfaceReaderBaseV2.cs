// -----------------------------------------------------------------------
// <copyright file="RegistryInterfaceReaderBaseV2.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureMutableParser.
//     SdmxStructureMutableParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureMutableParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureMutableParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    using System;
    using System.Collections.Generic;
    using System.Xml;

    using Estat.Sri.SdmxParseBase.Helper;
    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxStructureMutableParser.Model;
    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;

    /// <summary>
    ///     The registry interface reader base v 2.
    /// </summary>
    public abstract class RegistryInterfaceReaderBaseV2 : StructureReaderBaseV20, IRegistryInterfaceReader
    {
        /// <summary>
        ///     The sdmx RegistryInterface message object representation that is generated during the xml parsing
        /// </summary>
        private IRegistryInfo _registryInterface;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistryInterfaceReaderBaseV2" /> class.
        /// </summary>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        protected RegistryInterfaceReaderBaseV2(SdmxNamespaces namespaces)
            : base(namespaces)
        {
        }

        /// <summary>
        ///     Gets the sdmx RegistryInterface message object representation that is generated during the xml parsing
        /// </summary>
        public IRegistryInfo RegistryInterface
        {
            get
            {
                return this._registryInterface;
            }
        }

        /// <summary>
        ///     Parses the reader opened against the stream containing the contents of a SDMX-ML Registry message or
        ///     RegistryInterface structure contents and populates the given <see cref="IRegistryInfo" /> object.
        /// </summary>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="reader" /> is null
        /// </exception>
        /// <param name="registry">
        ///     The <see cref="IRegistryInfo" /> object to populate
        /// </param>
        /// <param name="reader">
        ///     The xml reader opened against the stream containing the structure contents
        /// </param>
        public void Read(IRegistryInfo registry, XmlReader reader)
        {
            if (registry == null)
            {
                throw new ArgumentNullException("registry");
            }

            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            this._registryInterface = registry;
            this.ReadContents(reader, registry);
        }

        /// <summary>
        ///     Create a ConstrainBean object
        /// </summary>
        /// <returns>
        ///     A ConstrainBean object
        /// </returns>
        protected IContentConstraintMutableObject CreateConstrain()
        {
            string value;
            if (this.Attributes.TryGetValue(
                NameTableCache.GetAttributeName(AttributeNameTable.ConstraintType), 
                out value))
            {
                switch (value)
                {
                    case "Content":
                        return new ContentConstraintMutableCore();
                }
            }

            return null;
        }

        /// <summary>
        ///     Create a StatusMessageBean
        /// </summary>
        /// <returns>
        ///     A StatusMessageBean object
        /// </returns>
        protected IStatusMessageInfo CreateStatusMessage()
        {
            var status = new StatusMessageInfo();
            status.Status = Helper.TrySetEnumFromAttribute(this.Attributes, AttributeNameTable.status, status.Status);
            return status;
        }

        /// <summary>
        ///     Handle Member Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent MemberBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected ElementActions HandleChildElements(IKeyValuesMutable parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.MemberValue))
            {
                return this.BuildElementActions(parent.KeyValues, DoNothingComplex, this.HandleTextChildElement);
            }

            return null;
        }

        /// <summary>
        ///     Handle Constraint Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent IConstraintMutableObject object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected ElementActions HandleChildElements(IContentConstraintMutableObject parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            ElementActions actions = null;
            if (NameTableCache.IsElement(localName, ElementNameTable.CubeRegion))
            {
                var cb = new CubeRegionMutableCore();
                bool isIncluded = Helper.TrySetFromAttribute(this.Attributes, AttributeNameTable.isIncluded, true);
                if (isIncluded)
                {
                    parent.IncludedCubeRegion = cb;
                }
                else
                {
                    parent.ExcludedCubeRegion = cb;
                }

                actions = this.BuildElementActions(cb, this.HandleChildElements, DoNothing);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.ReleaseCalendar))
            {
                parent.ReleaseCalendar = new ReleaseCalendarMutableCore();
                actions = this.BuildElementActions(
                    parent.ReleaseCalendar, 
                    DoNothingComplex, 
                    this.HandleTextChildElement);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.ReferencePeriod))
            {
                parent.ReferencePeriod = new ReferencePeriodMutableCore();
                parent.ReferencePeriod.StartTime = Helper.TrySetFromAttribute(
                    this.Attributes, 
                    AttributeNameTable.startTime, 
                    parent.ReferencePeriod.StartTime);
                parent.ReferencePeriod.EndTime = Helper.TrySetFromAttribute(
                    this.Attributes, 
                    AttributeNameTable.endTime, 
                    parent.ReferencePeriod.EndTime);
                actions = this.BuildElementActions(parent.ReferencePeriod, DoNothingComplex, DoNothing);
            }

            return actions;
        }

        /// <summary>
        ///     Handle CubeRegion Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent ICubeRegionMutableObject object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected ElementActions HandleChildElements(ICubeRegionMutableObject parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            ElementActions actions = null;
            if (NameTableCache.IsElement(localName, ElementNameTable.Member))
            {
                IKeyValuesMutable member = new KeyValuesMutableImpl();

                ////var isIncluded = Helper.TrySetFromAttribute(this.Attributes, AttributeNameTable.isIncluded, true);
                parent.KeyValues.Add(member);
                actions = this.BuildElementActions(member, this.HandleChildElements, this.HandleTextChildElement);
            }

            return actions;
        }

        /// <summary>
        ///     Handle DataflowRef Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent DataflowRefBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected ElementActions HandleChildElements(IDataflowReferenceInfo parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            ////if (NameTableCache.IsElement(localName, ElementNameTable.Datasource))
            ////{
            ////    var dataSource = new IDataSourceMutableObject();
            ////    parent.Datasource = dataSource;
            ////    current = dataSource;
            ////}
            ////else 
            ElementActions actions = null;
            if (NameTableCache.IsElement(localName, ElementNameTable.Constraint))
            {
                IContentConstraintMutableObject constrain = this.CreateConstrain();
                parent.Constraint = constrain;
                actions = this.AddNameableAction(constrain, this.HandleChildElements, this.HandleTextChildElement);
            }

            return actions;
        }

        /// <summary>
        ///     The handle text child element.
        /// </summary>
        /// <param name="c">
        ///     The c.
        /// </param>
        /// <param name="localName">
        ///     The local name.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="c"/> is <see langword="null" />.</exception>
        protected void HandleTextChildElement(IContentConstraintMutableObject c, object localName)
        {
            if (c == null)
            {
                throw new ArgumentNullException("c");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.ConstraintID))
            {
                c.Id = this.Text;
            }
        }

        /// <summary>
        ///     Handle StatusMessage Child simple elements
        /// </summary>
        /// <param name="parent">
        ///     The parent StatusMessageBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected void HandleTextChildElement(IStatusMessageInfo parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.MessageText))
            {
                parent.MessageTexts.Add(new TextTypeWrapperMutableCore { Value = this.Text, Locale = this.Lang });
            }
        }

        /// <summary>
        ///     Handle MemberValue Child Text elements
        /// </summary>
        /// <param name="parent">
        ///     The parent MemberValueBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected void HandleTextChildElement(IList<string> parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.Value))
            {
                parent.Add(this.Text);
            }
        }

        /// <summary>
        ///     Handle Member Child Text elements
        /// </summary>
        /// <param name="parent">
        ///     The parent MemberValueBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected void HandleTextChildElement(IKeyValuesMutable parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.ComponentRef))
            {
                parent.Id = this.Text;
            }
        }

        /// <summary>
        ///     Handle A Reference based class Child Text elements
        /// </summary>
        /// <param name="parent">
        ///     The parent reference object
        /// </param>
        /// <param name="localName">
        ///     The name of the current XML element
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        protected void HandleTextChildElement(IReferenceInfo parent, object localName)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (NameTableCache.IsElement(localName, ElementNameTable.URN))
            {
                parent.URN = Helper.TrySetUri(this.Text);
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.AgencyID))
            {
                parent.AgencyId = this.Text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Version))
            {
                parent.Version = this.Text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.MetadataflowID)
                     || NameTableCache.IsElement(localName, ElementNameTable.DataflowID)
                     || NameTableCache.IsElement(localName, ElementNameTable.CodelistID)
                     || NameTableCache.IsElement(localName, ElementNameTable.CategorySchemeID)
                     || NameTableCache.IsElement(localName, ElementNameTable.ConceptSchemeID)
                     || NameTableCache.IsElement(localName, ElementNameTable.OrganisationSchemeID)
                     || NameTableCache.IsElement(localName, ElementNameTable.KeyFamilyID)
                     || NameTableCache.IsElement(localName, ElementNameTable.MetadataStructureID)
                     || NameTableCache.IsElement(localName, ElementNameTable.HierarchicalCodelistID))
            {
                parent.ID = this.Text;
            }
        }

        /// <summary>
        ///     Handle top level elements.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="localName">
        ///     The local name.
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        protected override ElementActions HandleTopLevel(IMutableObjects parent, object localName)
        {
            return null;
        }

        /// <summary>
        ///     Read contents from <paramref name="reader" /> to <paramref name="registry" />.
        /// </summary>
        /// <param name="reader">
        ///     The reader.
        /// </param>
        /// <param name="registry">
        ///     The registry.
        /// </param>
        protected abstract void ReadContents(XmlReader reader, IRegistryInfo registry);

        /// <summary>
        ///     Handle <see cref="IReleaseCalendarMutableObject" /> Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent <see cref="IReleaseCalendarMutableObject" /> object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        private void HandleTextChildElement(IReleaseCalendarMutableObject parent, object localName)
        {
            if (NameTableCache.IsElement(localName, ElementNameTable.Periodicity))
            {
                parent.Periodicity = this.Text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Offset))
            {
                parent.Offset = this.Text;
            }
            else if (NameTableCache.IsElement(localName, ElementNameTable.Tolerance))
            {
                parent.Tolerance = this.Text;
            }
        }
    }
}