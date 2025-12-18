// -----------------------------------------------------------------------
// <copyright file="RegistryInterfaceWriterBaseV2.cs" company="EUROSTAT">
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
using System;
using System.Collections.Generic;
using System.Xml;

using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxStructureMutableParser.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;

namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    /// <summary>
    ///     The registry interface writer base v 2.
    /// </summary>
    public abstract class RegistryInterfaceWriterBaseV2 : StructureWriterBaseV2
    {
        /// <summary>
        ///     Contains the common prefix that will be used by this message.
        /// </summary>
        private readonly string _commonPrefix;

        /// <summary>
        ///     The default ns.
        /// </summary>
        private readonly NamespacePrefixPair _defaultNs;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistryInterfaceWriterBaseV2" /> class.
        /// </summary>
        /// <exception cref="System.ArgumentNullException">
        ///     writer is null
        /// </exception>
        /// <param name="writer">
        ///     The XmlTextWriter object use to actually perform the writing
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        protected RegistryInterfaceWriterBaseV2(XmlWriter writer, SdmxNamespaces namespaces)
            : base(writer, namespaces)
        {
            _commonPrefix = Namespaces.Common.Prefix;
            _defaultNs = Namespaces.Registry;
        }

        /// <summary>
        ///     Gets the default ns.
        /// </summary>
        protected override NamespacePrefixPair DefaultNS
        {
            get
            {
                return _defaultNs;
            }
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="codelistRef">
        ///     The reference to write
        /// </param>
        protected void WriteCodeListRef(IReferenceInfo codelistRef)
        {
            WriteStartElement(DefaultNS, ElementNameTable.CodelistRef);
            WriteCommonRef(codelistRef, ElementNameTable.CodelistID);
        }

        /// <summary>
        ///     Write Constraint
        /// </summary>
        /// <param name="constrain">
        ///     The IConstraintMutableObject to write
        /// </param>
        protected void WriteConstrain(IContentConstraintMutableObject constrain)
        {
            if (constrain != null)
            {
                WriteStartElement(DefaultNS, ElementNameTable.Constraint);
                TryWriteAttribute(AttributeNameTable.ConstraintType, "Content");
                TryToWriteElement(_commonPrefix, ElementNameTable.ConstraintID, constrain.Id);
                WriteCubeRegion(constrain.IncludedCubeRegion, true);
                WriteCubeRegion(constrain.ExcludedCubeRegion, false);

                //////this.WriteMetadataConceptSet(constrain.);
                WriteKeySet(constrain.IncludedSeriesKeys, true);
                WriteKeySet(constrain.ExcludedSeriesKeys, false);

                WriteReleaseCalendar(constrain.ReleaseCalendar);
                WriteReferencePeriod(constrain.ReferencePeriod);
                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write Data source
        /// </summary>
        /// <param name="dataSource">
        ///     The IDataSourceMutableObject to write
        /// </param>
        protected void WriteDataSource(IDataSourceMutableObject dataSource)
        {
            if (dataSource != null)
            {
                WriteStartElement(DefaultNS, ElementNameTable.Datasource);
                TryToWriteElement(DefaultNS, ElementNameTable.SimpleDatasource, dataSource.SimpleDatasource);
                {
                    WriteStartElement(DefaultNS, ElementNameTable.QueryableDatasource);
                    WriteAttribute(AttributeNameTable.isRESTDatasource, dataSource.RESTDatasource);
                    WriteAttribute(AttributeNameTable.isWebServiceDatasource, dataSource.WebServiceDatasource);
                    TryToWriteElement(DefaultNS, ElementNameTable.DataUrl, dataSource.DataUrl);
                    TryToWriteElement(DefaultNS, ElementNameTable.WSDLUrl, dataSource.WSDLUrl);
                    WriteEndElement();
                }

                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write a Ref type element
        /// </summary>
        /// <param name="refBean">
        ///     The <see cref="IReferenceInfo" /> based object
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="refBean"/> is <see langword="null" />.</exception>
        protected void WriteRef(IReferenceInfo refBean)
        {
            if (refBean == null)
            {
                throw new ArgumentNullException("refBean");
            }

            switch (refBean.SdmxStructure)
            {
                case SdmxStructureEnumType.Dataflow:
                    var dataflowReferenceInfo = refBean as IDataflowReferenceInfo;
                    if (dataflowReferenceInfo != null)
                    {
                        WriteDataflowRef(dataflowReferenceInfo);
                    }
                    else
                    {
                        WriteDataflowRefBasic(refBean);
                    }

                    break;
                case SdmxStructureEnumType.CategoryScheme:
                    WriteCategorySchemeRef(refBean);
                    break;
                case SdmxStructureEnumType.CodeList:
                    WriteCodeListRef(refBean);
                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    WriteConceptSchemeRef(refBean);
                    break;
                case SdmxStructureEnumType.OrganisationScheme:
                    WriteOrganisationSchemeRef(refBean);
                    break;
                case SdmxStructureEnumType.Dsd:
                    WriteDsdRef(refBean);
                    break;
                case SdmxStructureEnumType.Msd:
                    WriteMetadataStructureRef(refBean);
                    break;
                case SdmxStructureEnumType.MetadataFlow:
                    WriteMetadataflowRef(refBean);
                    break;
                case SdmxStructureEnumType.HierarchicalCodelist:
                    WriteHierarchicalCodeListRef(refBean);
                    break;

                default:
                    return;
            }

            WriteEndElement();
        }

        /// <summary>
        ///     Write StatusMessage
        /// </summary>
        /// <param name="statusMessage">
        ///     The StatusMessageBean to write
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="statusMessage"/> is <see langword="null" />.</exception>
        protected void WriteStatusMessage(IStatusMessageInfo statusMessage)
        {
            if (statusMessage == null)
            {
                throw new ArgumentNullException("statusMessage");
            }

            WriteStartElement(DefaultNS, ElementNameTable.StatusMessage);
            TryWriteAttribute(AttributeNameTable.status, statusMessage.Status.ToString());
            foreach (ITextTypeWrapperMutableObject text in statusMessage.MessageTexts)
            {
                WriteTextType(DefaultNS, text, ElementNameTable.MessageText);
            }

            WriteEndElement(); // </StatusMessage>
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="categorySchemeRefBean">
        ///     The reference to write
        /// </param>
        private void WriteCategorySchemeRef(IReferenceInfo categorySchemeRefBean)
        {
            WriteStartElement(DefaultNS, ElementNameTable.CategorySchemeRef);
            WriteCommonRef(categorySchemeRefBean, ElementNameTable.CategorySchemeID);
        }

        /// <summary>
        ///     Write common IReferenceInfo elements
        /// </summary>
        /// <param name="refBean">
        ///     The IReferenceInfo to write
        /// </param>
        /// <param name="id">
        ///     The name of the element
        /// </param>
        private void WriteCommonRef(IReferenceInfo refBean, ElementNameTable id)
        {
            TryToWriteElement(DefaultNS, ElementNameTable.URN, refBean.URN);
            TryToWriteElement(DefaultNS, ElementNameTable.AgencyID, refBean.AgencyId);
            TryToWriteElement(DefaultNS, id, refBean.ID);
            TryToWriteElement(DefaultNS, ElementNameTable.Version, refBean.Version);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="conceptScheme">
        ///     The reference to write
        /// </param>
        private void WriteConceptSchemeRef(IReferenceInfo conceptScheme)
        {
            WriteStartElement(DefaultNS, ElementNameTable.ConceptSchemeRef);
            WriteCommonRef(conceptScheme, ElementNameTable.ConceptSchemeID);
        }

        /// <summary>
        ///     Write CubeRegion
        /// </summary>
        /// <param name="cubeRegion">
        ///     The ICubeRegionMutableObject to write
        /// </param>
        /// <param name="isIncluded">
        ///     Specifies whether the <paramref name="cubeRegion" /> is included
        /// </param>
        private void WriteCubeRegion(ICubeRegionMutableObject cubeRegion, bool isIncluded)
        {
            if (cubeRegion != null)
            {
                WriteStartElement(_commonPrefix, ElementNameTable.CubeRegion);
                WriteAttribute(AttributeNameTable.isIncluded, isIncluded);
                foreach (IKeyValuesMutable member in cubeRegion.KeyValues)
                {
                    WriteMember(member, isIncluded);
                }

                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="dataflow">
        ///     The reference to write
        /// </param>
        private void WriteDataflowRef(IDataflowReferenceInfo dataflow)
        {
            WriteDataflowRefBasic(dataflow);

            ////this.WriteDataSource(dataflow.Datasource);
            WriteConstrain(dataflow.Constraint);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="dataflow">
        ///     The reference to write
        /// </param>
        private void WriteDataflowRefBasic(IReferenceInfo dataflow)
        {
            WriteStartElement(DefaultNS, ElementNameTable.DataflowRef);
            WriteCommonRef(dataflow, ElementNameTable.DataflowID);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="bean">
        ///     The reference to write
        /// </param>
        private void WriteDsdRef(IReferenceInfo bean)
        {
            WriteStartElement(DefaultNS, ElementNameTable.KeyFamilyRef);
            WriteCommonRef(bean, ElementNameTable.KeyFamilyID);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="bean">
        ///     The reference to write
        /// </param>
        private void WriteHierarchicalCodeListRef(IReferenceInfo bean)
        {
            WriteStartElement(DefaultNS, ElementNameTable.HierarchicalCodelistRef);
            WriteCommonRef(bean, ElementNameTable.HierarchicalCodelistID);
        }

        /// <summary>
        ///     Write Key
        /// </summary>
        /// <param name="key">
        ///     Write the KeyBean
        /// </param>
        private void WriteKey(IEnumerable<IKeyValue> key)
        {
            if (key != null)
            {
                WriteStartElement(DefaultNS, ElementNameTable.Key);
                foreach (IKeyValue keyValue in key)
                {
                    TryToWriteElement(DefaultNS, ElementNameTable.ComponentRef, keyValue.Concept);
                    TryToWriteElement(DefaultNS, ElementNameTable.Value, keyValue.Code);
                }

                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write KeySet
        /// </summary>
        /// <param name="set">
        ///     The KeySetBean to write
        /// </param>
        /// <param name="isIncluded">
        ///     A value indication whether the <paramref name="set" /> is included
        /// </param>
        private void WriteKeySet(IConstraintDataKeySetMutableObject set, bool isIncluded)
        {
            if (set != null)
            {
                foreach (IConstrainedDataKeyMutableObject keyValue in set.ConstrainedDataKeys)
                {
                    WriteStartElement(DefaultNS, ElementNameTable.KeySet);
                    WriteAttribute(AttributeNameTable.isIncluded, isIncluded);
                    WriteKey(keyValue.KeyValues);
                    WriteEndElement();
                }
            }
        }

        /// <summary>
        ///     Write Member
        /// </summary>
        /// <param name="member">
        ///     The MemberBean to write
        /// </param>
        /// <param name="isIncluded">
        ///     A value indication whether the <paramref name="member" /> is included
        /// </param>
        private void WriteMember(IKeyValuesMutable member, bool isIncluded)
        {
            if (member != null)
            {
                WriteStartElement(_commonPrefix, ElementNameTable.Member);
                WriteAttribute(AttributeNameTable.isIncluded, isIncluded);
                TryToWriteElement(_commonPrefix, ElementNameTable.ComponentRef, member.Id);
                foreach (string memberValue in member.KeyValues)
                {
                    WriteMemberValue(memberValue);
                }

                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write MemberValue
        /// </summary>
        /// <param name="memberValue">
        ///     The MemberValueBean to write
        /// </param>
        private void WriteMemberValue(string memberValue)
        {
            if (memberValue != null)
            {
                WriteStartElement(_commonPrefix, ElementNameTable.MemberValue);
                TryToWriteElement(_commonPrefix, ElementNameTable.Value, memberValue);
                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="dataflow">
        ///     The reference to write
        /// </param>
        private void WriteMetadataflowRef(IReferenceInfo dataflow)
        {
            WriteStartElement(DefaultNS, ElementNameTable.MetadataflowRef);
            WriteCommonRef(dataflow, ElementNameTable.MetadataflowID);

            ////this.WriteDataSource(dataflow.Datasource);
            ////this.WriteConstrain(dataflow.Constraint);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="bean">
        ///     The reference to write
        /// </param>
        private void WriteMetadataStructureRef(IReferenceInfo bean)
        {
            WriteStartElement(DefaultNS, ElementNameTable.MetadataStructureRef);
            WriteCommonRef(bean, ElementNameTable.MetadataStructureID);
        }

        /// <summary>
        ///     Write the specified reference
        /// </summary>
        /// <param name="bean">
        ///     The reference to write
        /// </param>
        private void WriteOrganisationSchemeRef(IReferenceInfo bean)
        {
            WriteStartElement(DefaultNS, ElementNameTable.OrganisationSchemeRef);
            WriteCommonRef(bean, ElementNameTable.OrganisationSchemeID);
        }

        /// <summary>
        ///     Write ReferencePeriod
        /// </summary>
        /// <param name="period">
        ///     The IReferencePeriodMutableObject to write
        /// </param>
        private void WriteReferencePeriod(IReferencePeriodMutableObject period)
        {
            if (period != null)
            {
                WriteStartElement(_commonPrefix, ElementNameTable.ReferencePeriod);
                TryWriteAttribute(AttributeNameTable.startTime, period.StartTime);
                TryWriteAttribute(AttributeNameTable.endTime, period.EndTime);
                WriteEndElement();
            }
        }

        /// <summary>
        ///     Write ReleaseCalendar
        /// </summary>
        /// <param name="releaseCalendar">
        ///     The IReleaseCalendarMutableObject to write
        /// </param>
        private void WriteReleaseCalendar(IReleaseCalendarMutableObject releaseCalendar)
        {
            if (releaseCalendar != null)
            {
                WriteStartElement(_commonPrefix, ElementNameTable.ReleaseCalendar);
                TryToWriteElement(_commonPrefix, ElementNameTable.Periodicity, releaseCalendar.Periodicity);
                TryToWriteElement(_commonPrefix, ElementNameTable.Offset, releaseCalendar.Offset);
                TryToWriteElement(_commonPrefix, ElementNameTable.Tolerance, releaseCalendar.Tolerance);
                WriteEndElement();
            }
        }
    }
}