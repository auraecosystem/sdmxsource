// -----------------------------------------------------------------------
// <copyright file="AttributeXmlBuilder.cs" company="EUROSTAT">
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

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     Builds a v2 AttributeType from a schema independent IAttributeObject
    /// </summary>
    public class AttributeXmlBuilder : AbstractBuilder, IBuilder<AttributeType, IAttributeObject>
    {
        /// <summary>
        /// The _component role builder
        /// </summary>
        private readonly IBuilder<ComponentRole, IStructureReference> _componentRoleBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeXmlBuilder"/> class.
        /// </summary>
        /// <param name="builderFactory">The builder factory.</param>
        /// <exception cref="System.ArgumentNullException">builderFactory is null</exception>
        public AttributeXmlBuilder(IBuilderFactory builderFactory)
        {
            if (builderFactory == null)
            {
                throw new ArgumentNullException("builderFactory");
            }

            this._componentRoleBuilder = builderFactory.GetBuilder<ComponentRole, IStructureReference>();
        }

        /// <summary>
        ///     Build <see cref="AttributeType" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="AttributeType" /> from <paramref name="buildFrom" />.
        /// </returns>
        /// <exception cref="ArgumentException">
        ///     Unknown assignment status
        ///     -or-
        ///     Unknown attachment level
        /// </exception>
        public virtual AttributeType Build(IAttributeObject buildFrom)
        {
            var builtObj = new AttributeType();
            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            string str0 = buildFrom.AssignmentStatus;
            if (!string.IsNullOrWhiteSpace(str0))
            {
                switch (buildFrom.AssignmentStatus)
                {
                    case AssignmentStatusTypeConstants.Conditional:
                    case AssignmentStatusTypeConstants.Mandatory:
                        builtObj.assignmentStatus = buildFrom.AssignmentStatus;
                        break;
                    default:
                        throw new ArgumentException("Unknown assignment status: " + buildFrom.AssignmentStatus);
                }
            }

            string value = buildFrom.AttachmentGroup;
            if (!string.IsNullOrWhiteSpace(value))
            {
                var arr = new string[1];
                arr[0] = buildFrom.AttachmentGroup;
                builtObj.AttachmentGroup = arr;
            }

            switch (buildFrom.AttachmentLevel)
            {
                case AttributeAttachmentLevel.DataSet:
                    builtObj.attachmentLevel = AttachmentLevelTypeConstants.DataSet;
                    break;
                case AttributeAttachmentLevel.DimensionGroup:
                    builtObj.attachmentLevel = AttachmentLevelTypeConstants.Series;
                    break;
                case AttributeAttachmentLevel.Observation:
                    builtObj.attachmentLevel = AttachmentLevelTypeConstants.Observation;
                    break;
                case AttributeAttachmentLevel.Group:
                    builtObj.attachmentLevel = AttachmentLevelTypeConstants.Group;
                    break;
                default:
                    throw new ArgumentException("Unknown attachment level: " + buildFrom.AssignmentStatus);
            }

            if (buildFrom.HasCodedRepresentation())
            {
                IMaintainableRefObject maintRef = buildFrom.Representation.Representation.MaintainableReference;
                string str1 = maintRef.MaintainableId;
                if (!string.IsNullOrWhiteSpace(str1))
                {
                    builtObj.codelist = maintRef.MaintainableId;
                }

                string str2 = maintRef.AgencyId;
                if (!string.IsNullOrWhiteSpace(str2))
                {
                    builtObj.codelistAgency = maintRef.AgencyId;
                }

                string str3 = maintRef.Version;
                if (!string.IsNullOrWhiteSpace(str3))
                {
                    builtObj.codelistVersion = VersionableUtil.FormatVersionForSdmx21(maintRef.Version);
                }
            }

            if (buildFrom.ConceptRef != null)
            {
                IMaintainableRefObject maintRef0 = buildFrom.ConceptRef.MaintainableReference;
                string str2 = maintRef0.AgencyId;
                if (!string.IsNullOrWhiteSpace(str2))
                {
                    builtObj.conceptSchemeAgency = maintRef0.AgencyId;
                }

                string str3 = maintRef0.MaintainableId;
                if (!string.IsNullOrWhiteSpace(str3))
                {
                    builtObj.conceptSchemeRef = maintRef0.MaintainableId;
                }

                string str4 = buildFrom.ConceptRef.ChildReference.Id;
                if (!string.IsNullOrWhiteSpace(str4))
                {
                    builtObj.conceptRef = buildFrom.ConceptRef.ChildReference.Id;
                }

                string str1 = maintRef0.Version;
                if (!string.IsNullOrWhiteSpace(str1))
                {
                    builtObj.conceptVersion = VersionableUtil.FormatVersionForSdmx21(maintRef0.Version);
                }
            }

            this.BuildRoles(buildFrom, builtObj);

            if (buildFrom.Representation != null && buildFrom.Representation.TextFormat != null)
            {
                var textFormatType = new TextFormatType();
                this.PopulateTextFormatType(textFormatType, buildFrom.Representation.TextFormat);
                builtObj.TextFormat = textFormatType;
            }

            if (buildFrom.Id.Equals("TimeFormat"))
            {
                builtObj.isTimeFormat = true;
            }

            return builtObj;
        }

        /// <summary>
        /// Builds the data attribute roles.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="builtObj">The built object.</param>
        private void BuildRoles(IAttributeObject buildFrom, AttributeType builtObj)
        {
            if (this._componentRoleBuilder != null)
            {
                foreach (var reference in buildFrom.ConceptRoles)
                {
                    var componentRole = this._componentRoleBuilder.Build(reference);
                    switch (componentRole)
                    {
                        case ComponentRole.Count:
                            builtObj.isCountAttribute = true;
                            break;
                        case ComponentRole.NonObservationalTime:
                            builtObj.isNonObservationalTimeAttribute = true;
                            break;
                        case ComponentRole.Identity:
                            builtObj.isIdentityAttribute = true;
                            break;
                        case ComponentRole.Entity:
                            builtObj.isEntityAttribute = true;
                            break;
                        case ComponentRole.Frequency:
                            builtObj.isFrequencyAttribute = true;
                            break;
                    }
                }
            }
        }
    }
}