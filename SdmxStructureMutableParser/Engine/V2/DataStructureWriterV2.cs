// -----------------------------------------------------------------------
// <copyright file="DataStructureWriterV2.cs" company="EUROSTAT">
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

using Estat.Sri.SdmxParseBase.Helper;
using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    /// <summary>
    ///     The data structure writer v 2.
    /// </summary>
    internal class DataStructureWriterV2 : StructureWriterBaseV2, IMutableWriter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureWriterV2" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        public DataStructureWriterV2(XmlWriter writer, SdmxNamespaces namespaces)
            : base(writer, namespaces)
        {
        }

        /// <summary>
        ///     The write.
        /// </summary>
        /// <param name="structure">
        ///     The structure.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="structure"/> is <see langword="null" />.</exception>
        public void Write(IMutableObjects structure)
        {
            if (structure == null)
            {
                throw new ArgumentNullException("structure");
            }

            WriteKeyFamilies(structure.DataStructures);
        }

        /// <summary>
        ///     Returns true if the specified <paramref name="artefact" /> has components.
        /// </summary>
        /// <param name="artefact">
        ///     The DSD
        /// </param>
        /// <returns>
        ///     The true if the specified <paramref name="artefact" /> has components; otherwise false.
        /// </returns>
        private static bool HasComponents(IDataStructureMutableObject artefact)
        {
            return (artefact.Dimensions.Count > 0)
                   || (artefact.AttributeList != null && artefact.AttributeList.Attributes.Count > 0)
                   || artefact.MeasureList != null || artefact.Groups.Count > 0;
        }

        /// <summary>
        ///     Write a KeyFamily/Components/Dimensions element from a IDimensionMutableObject object
        /// </summary>
        /// <param name="dimension">
        ///     The IDimensionMutableObject object to write
        /// </param>
        /// <param name="helper">
        ///     Helper class for SDMX v2.0 cross-sectional
        /// </param>
        private void WriteComponent(IDimensionMutableObject dimension, CrossSectionalDsdHelper helper)
        {
            if (dimension.TimeDimension)
            {
                WriteStartElement(DefaultPrefix, ElementNameTable.TimeDimension);
            }
            else
            {
                WriteStartElement(DefaultPrefix, ElementNameTable.Dimension);
                TryWriteAttribute(AttributeNameTable.isMeasureDimension, dimension.MeasureDimension);
                TryWriteAttribute(AttributeNameTable.isFrequencyDimension, dimension.FrequencyDimension);
            }

            WriteComponentAttributes(dimension);
            if (dimension.MeasureDimension)
            {
                WriteRepresentation(helper.GetRepresentation(dimension));
            }
            else
            {
                WriteRepresentation(dimension.Representation);
            }

            helper.WriteCrossComponentAttributes(dimension, TryWriteAttribute);

            ParseComponentRoles(dimension);
            WriteComponentContent(dimension);
            WriteEndElement();
        }

        /// <summary>
        /// Parses the component roles.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        private void ParseComponentRoles(IDimensionMutableObject dimension)
        {
            if (ComponentRoleBuilder != null)
            {
                foreach (var structureReference in dimension.ConceptRole)
                {
                    var componentRole = ComponentRoleBuilder.Build(structureReference);
                    switch (componentRole)
                    {
                        case ComponentRole.Count:
                            TryWriteAttribute(AttributeNameTable.isCountDimension, true);
                            break;
                        case ComponentRole.NonObservationalTime:
                            TryWriteAttribute(AttributeNameTable.isNonObservationTimeDimension, true);
                            break;
                        case ComponentRole.Identity:
                            TryWriteAttribute(AttributeNameTable.isIdentityDimension, true);
                            break;
                        case ComponentRole.Entity:
                            TryWriteAttribute(AttributeNameTable.isEntityDimension, true);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Parses the component roles.
        /// </summary>
        /// <param name="dataAttribute">The DSD attribute.</param>
        private void ParseComponentRoles(IAttributeMutableObject dataAttribute)
        {
            if (ComponentRoleBuilder != null)
            {
                foreach (var structureReference in dataAttribute.ConceptRoles)
                {
                    var componentRole = ComponentRoleBuilder.Build(structureReference);
                    switch (componentRole)
                    {
                        case ComponentRole.Count:
                            TryWriteAttribute(AttributeNameTable.isCountAttribute, true);
                            break;
                        case ComponentRole.NonObservationalTime:
                            TryWriteAttribute(AttributeNameTable.isNonObservationalTimeAttribute, true);
                            break;
                        case ComponentRole.Identity:
                            TryWriteAttribute(AttributeNameTable.isIdentityAttribute, true);
                            break;
                        case ComponentRole.Entity:
                            TryWriteAttribute(AttributeNameTable.isEntityAttribute, true);
                            break;
                        case ComponentRole.Frequency:
                            TryWriteAttribute(AttributeNameTable.isFrequencyAttribute, true);
                            break;
                    }
                }
            }
        }

        /// <summary>
        ///     Write a KeyFamily/Components/Attribute element from a IAttributeMutableObject object
        /// </summary>
        /// <param name="attribute">
        ///     The IAttributeMutableObject object to write
        /// </param>
        /// <param name="helper">
        ///     The helper.
        /// </param>
        private void WriteComponent(IAttributeMutableObject attribute, CrossSectionalDsdHelper helper)
        {
            WriteStartElement(DefaultPrefix, ElementNameTable.Attribute);
            WriteComponentAttributes(attribute);
            WriteRepresentation(attribute.Representation);
            helper.WriteCrossComponentAttributes(attribute, TryWriteAttribute);

            /* 
                  <xs:attribute name="attachmentLevel" type="structure:AttachmentLevelType" use="required"/>
                <xs:attribute name="assignmentStatus" type="structure:AssignmentStatusType" use="required"/>
                <xs:attribute name="isTimeFormat" type="xs:boolean" default="false"/>
                <xs:attribute name="isEntityAttribute" type="xs:boolean" default="false"/>
                <xs:attribute name="isNonObservationalTimeAttribute" type="xs:boolean" default="false"/>
                <xs:attribute name="isCountAttribute" type="xs:boolean" default="false"/>
                <xs:attribute name="isFrequencyAttribute" type="xs:boolean" default="false"/>
                <xs:attribute name="isIdentityAttribute" type="xs:boolean" default="false"/>
             */
            TryWriteAttribute(AttributeNameTable.attachmentLevel, Helper.GetAttachmentLevelV2(attribute.AttachmentLevel));
            TryWriteAttribute(AttributeNameTable.assignmentStatus, attribute.AssignmentStatus);
            TryWriteAttribute(AttributeNameTable.isTimeFormat, "TimeFormat".Equals(attribute.Id));

            ParseComponentRoles(attribute);
           
            WriteComponentContent(attribute);

            /*
             * <xs:element name="AttachmentGroup" type="common:IDType" minOccurs="0" maxOccurs="unbounded"/>
            <xs:element name="AttachmentMeasure" type="common:IDType" minOccurs="0" maxOccurs="unbounded"/>
             */
            TryToWriteElement(DefaultNS, ElementNameTable.AttachmentGroup, attribute.AttachmentGroup);

            helper.WriteAttachementMeasures(attachmentMeasure => TryToWriteElement(DefaultNS, ElementNameTable.AttachmentMeasure, attachmentMeasure), attribute.ConceptRef.ChildReference.Id);

            WriteEndElement();
        }

        /// <summary>
        ///     Write a KeyFamily/Components/PrimaryMeasure element from a IPrimaryMeasureMutableObject object
        /// </summary>
        /// <param name="pm">
        ///     The IPrimaryMeasureMutableObject object to write
        /// </param>
        private void WriteComponent(IPrimaryMeasureMutableObject pm)
        {
            WriteStartElement(DefaultPrefix, ElementNameTable.PrimaryMeasure);
            WriteComponentAttributes(pm);
            WriteRepresentation(pm.Representation);
            WriteComponentContent(pm);
            WriteEndElement();
        }

        /// <summary>
        ///     Write a KeyFamily/Components/CrossSectionalMeasure element from a ICrossSectionalMeasureMutableObject object
        /// </summary>
        /// <param name="xsm">
        ///     The ICrossSectionalMeasureMutableObject object to write
        /// </param>
        private void WriteComponent(ICrossSectionalMeasureMutableObject xsm)
        {
            WriteStartElement(DefaultPrefix, ElementNameTable.CrossSectionalMeasure);
            WriteComponentAttributes(xsm);
            WriteRepresentation(xsm.Representation);
            TryWriteAttribute(AttributeNameTable.measureDimension, xsm.MeasureDimension);
            TryWriteAttribute(AttributeNameTable.code, xsm.Code);
            WriteComponentContent(xsm);
            WriteEndElement();
        }

        /// <summary>
        ///     Write the common xml attribute of a Component
        /// </summary>
        /// <param name="component">
        ///     The IComponentMutableObject object
        /// </param>
        private void WriteComponentAttributes(IComponentMutableObject component)
        {
            IStructureReference concept = component.ConceptRef;
            TryWriteAttribute(AttributeNameTable.conceptRef, concept.ChildReference.Id);
            TryWriteAttribute(AttributeNameTable.conceptSchemeRef, concept.MaintainableReference.MaintainableId);
            TryWriteAttribute(AttributeNameTable.conceptSchemeAgency, concept.MaintainableReference.AgencyId);

            //// TODO -- use either MT or ESTAT extensions. NSI Client needs those extensions either.
            ////if (this.TargetSchema == SdmxSchema.VersionTwoPointZeroEuroStat)
            ////{
            ////TryWriteAttribute(AttributeNameTable.conceptSchemeVersion, concept.MaintainableReference.Version);
            TryWriteAttribute(AttributeNameTable.conceptSchemeVersion, concept.MaintainableReference.Version);

            ////}
        }

        /// <summary>
        ///     Write the common element of a Component
        /// </summary>
        /// <param name="component">
        ///     The IComponentMutableObject object
        /// </param>
        private void WriteComponentContent(IComponentMutableObject component)
        {
            if (component.Representation != null && component.Representation.TextFormat != null)
            {
                WriteTextFormat(component.Representation.TextFormat);
            }

            WriteAnnotations(ElementNameTable.Annotations, component.Annotations);
        }

        /// <summary>
        ///     Write a KeyFamily/Components/Group element from a IGroupMutableObject
        /// </summary>
        /// <param name="group">
        ///     The IGroupMutableObject object to write
        /// </param>
        private void WriteGroup(IGroupMutableObject group)
        {
            WriteStartElement(DefaultPrefix, ElementNameTable.Group);
            WriteAttributeString(AttributeNameTable.id, group.Id);

            foreach (string dim in group.DimensionRef)
            {
                TryToWriteElement(DefaultPrefix, ElementNameTable.DimensionRef, dim);
            }

            ////TryToWriteElement(this.DefaultPrefix, ElementNameTable.DimensionRefs, group.AttachmentConstraintRef);
            WriteEndElement();
        }

        /// <summary>
        ///     Write the Structure/KeyFamilies included in <paramref name="dataStructures" />
        /// </summary>
        /// <param name="dataStructures">
        ///     The list of DSD.
        /// </param>
        private void WriteKeyFamilies(IEnumerable<IDataStructureMutableObject> dataStructures)
        {
            WriteStartElement(RootNamespace, ElementNameTable.KeyFamilies);
            foreach (IDataStructureMutableObject artefact in dataStructures)
            {
                WriteMaintainableArtefact(ElementNameTable.KeyFamily, artefact);
                if (HasComponents(artefact))
                {
                    WriteStartElement(DefaultPrefix, ElementNameTable.Components);
                    var helper = new CrossSectionalDsdHelper(artefact);

                    //// TODO java 0.9.9 interface issue Missing Position from DimensionMutableBean
                    ////var orderedDimensions = new List<IDimensionMutableObject>(artefact.Dimensions);
                    ////orderedDimensions.Sort((o, mutableObject) => Comparer<int>.Default.Compare(o.Position, mutableObject.Position));
                    foreach (IDimensionMutableObject item in artefact.Dimensions)
                    {
                        WriteComponent(item, helper);
                    }

                    foreach (IGroupMutableObject group in artefact.Groups)
                    {
                        WriteGroup(group);
                    }

                    if (artefact.PrimaryMeasure != null)
                    {
                        WriteComponent(artefact.PrimaryMeasure);
                    }

                    helper.HandleCrossSectionalMeasures(WriteComponent);

                    if (artefact.AttributeList != null)
                    {
                        foreach (IAttributeMutableObject attribute in artefact.AttributeList.Attributes)
                        {
                            WriteComponent(attribute, helper);
                        }
                    }

                    WriteEndElement(); // Components
                }

                WriteAnnotations(ElementNameTable.Annotations, artefact.Annotations);
                WriteEndElement(); // KeyFamily
            }

            WriteEndElement();
        }

        /// <summary>
        ///     Write the representation xml attribute of a Component
        /// </summary>
        /// <param name="representation">
        ///     The representation object
        /// </param>
        private void WriteRepresentation(IRepresentationMutableObject representation)
        {
            if (representation != null && representation.Representation != null)
            {
                IMaintainableRefObject codelist = representation.Representation.MaintainableReference;

                TryWriteAttribute(AttributeNameTable.codelist, codelist.MaintainableId);
                TryWriteAttribute(AttributeNameTable.codelistVersion, codelist.Version);
                TryWriteAttribute(AttributeNameTable.codelistAgency, codelist.AgencyId);
            }
        }

        /// <summary>
        ///     The cross sectional DSD helper.
        /// </summary>
        private class CrossSectionalDsdHelper
        {
            /// <summary>
            ///     The _attribute map.
            /// </summary>
            private readonly IDictionaryOfLists<string, string> _attributeMap;

            /// <summary>
            ///     Gets the component concept id that attach to data set.
            /// </summary>
            private readonly HashSet<string> _crossDataSet;

            /// <summary>
            ///     Gets the component concept id that attach to group
            /// </summary>
            private readonly HashSet<string> _crossGroup;

            /// <summary>
            ///     Gets the component concept id that attach to measure
            /// </summary>
            private readonly HashSet<string> _crossObs;

            /// <summary>
            ///     Gets the component concept id that attach to section
            /// </summary>
            private readonly HashSet<string> _crossSection;

            /// <summary>
            ///     The _cross sectional.
            /// </summary>
            private readonly ICrossSectionalDataStructureMutableObject _crossSectional;

            /// <summary>
            ///     Initializes a new instance of the <see cref="CrossSectionalDsdHelper" /> class.
            /// </summary>
            /// <param name="dsd">
            ///     The DSD.
            /// </param>
            public CrossSectionalDsdHelper(IDataStructureMutableObject dsd)
            {
                _crossSectional = dsd as ICrossSectionalDataStructureMutableObject;
                if (_crossSectional != null)
                {
                    _crossDataSet = new HashSet<string>(_crossSectional.CrossSectionalAttachDataSet, StringComparer.Ordinal);
                    _crossGroup = new HashSet<string>(_crossSectional.CrossSectionalAttachGroup, StringComparer.Ordinal);
                    _crossSection = new HashSet<string>(_crossSectional.CrossSectionalAttachSection, StringComparer.Ordinal);
                    _crossObs = new HashSet<string>(_crossSectional.CrossSectionalAttachObservation, StringComparer.Ordinal);
                    _attributeMap = _crossSectional.AttributeToMeasureMap;
                }
            }

            /// <summary>
            ///     Returns the representation of the <paramref name="dimension" /> if it is measure and the parent DSD is
            ///     <see cref="ICrossSectionalDataStructureMutableObject" />
            /// </summary>
            /// <param name="dimension">
            ///     The measure dimension.
            /// </param>
            /// <returns>
            ///     The <see cref="IRepresentationMutableObject" />.
            /// </returns>
            public IRepresentationMutableObject GetRepresentation(IDimensionMutableObject dimension)
            {
                IStructureReference codelistRef;
                if (_crossSectional == null || !dimension.MeasureDimension || !_crossSectional.MeasureDimensionCodelistMapping.TryGetValue(dimension.ConceptRef.ChildReference.Id, out codelistRef))
                {
                    return dimension.Representation;
                }

                return new RepresentationMutableCore { Representation = codelistRef };
            }

            /// <summary>
            ///     The handle cross sectional measures.
            /// </summary>
            /// <param name="writeComponent">
            ///     The write component.
            /// </param>
            public void HandleCrossSectionalMeasures(Action<ICrossSectionalMeasureMutableObject> writeComponent)
            {
                if (_crossSectional == null)
                {
                    return;
                }

                foreach (ICrossSectionalMeasureMutableObject crossSectionalMeasureBean in
                    _crossSectional.CrossSectionalMeasures)
                {
                    writeComponent(crossSectionalMeasureBean);
                }
            }

            /// <summary>
            ///     Writes the attachment measures.
            /// </summary>
            /// <param name="action">
            ///     The action used to write the methods. The string parameter is the attachment measure
            /// </param>
            /// <param name="conceptRef">
            ///     The concept ref of the attribute.
            /// </param>
            public void WriteAttachementMeasures(Action<string> action, string conceptRef)
            {
                if (_crossSectional == null)
                {
                    return;
                }

                IList<string> list;
                if (_attributeMap.TryGetValue(conceptRef, out list))
                {
                    foreach (string attachmentMeasure in list)
                    {
                        action(attachmentMeasure);
                    }
                }
            }

            /// <summary>
            ///     The write cross component attributes.
            /// </summary>
            /// <param name="component">
            ///     The component.
            /// </param>
            /// <param name="tryWriteAttribute">
            ///     The try write attribute.
            /// </param>
            public void WriteCrossComponentAttributes(IComponentMutableObject component, Action<AttributeNameTable, bool> tryWriteAttribute)
            {
                if (_crossSectional == null)
                {
                    return;
                }

                string item = component.ConceptRef.ChildReference.Id;
                tryWriteAttribute(AttributeNameTable.crossSectionalAttachDataSet, _crossDataSet.Contains(item));

                tryWriteAttribute(AttributeNameTable.crossSectionalAttachGroup, _crossGroup.Contains(item));
                tryWriteAttribute(AttributeNameTable.crossSectionalAttachSection, _crossSection.Contains(item));
                tryWriteAttribute(AttributeNameTable.crossSectionalAttachObservation, _crossObs.Contains(item));
            }
        }
    }
}