// -----------------------------------------------------------------------
// <copyright file="MetadataStructureXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;
    using Org.Sdmxsource.Util;

    using DataSetTarget = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.DataSetTarget;
    using IdentifiableObjectTarget = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.IdentifiableObjectTarget;
    using MetadataAttribute = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.MetadataAttribute;
    using MetadataStructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.MetadataStructureType;
    using MetadataTarget = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.MetadataTarget;
    using ReportPeriodTarget = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.ReportPeriodTarget;
    using ReportStructure = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.ReportStructure;

    /// <summary>
    ///     The metadata structure xml codelistRef builder.
    /// </summary>
    public class MetadataStructureXmlBuilder : MaintainableAssembler, 
                                               IBuilder<MetadataStructureType, IMetadataStructureDefinitionObject>
    {
        /// <summary>
        ///     The component assembler.
        /// </summary>
        private readonly ComponentAssembler<IdentifiableObjectRepresentationType> _componentAssembler =
            new ComponentAssembler<IdentifiableObjectRepresentationType>();

        /// <summary>
        ///     The data type builder.
        /// </summary>
        private readonly DataTypeBuilder _dataTypeBuilder = new DataTypeBuilder();

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="MetadataStructureType" />.
        /// </returns>
        public virtual MetadataStructureType Build(IMetadataStructureDefinitionObject buildFrom)
        {
            var builtObj = new MetadataStructureType();
            this.AssembleMaintainable(builtObj, buildFrom);
            if (ObjectUtil.ValidCollection(buildFrom.MetadataTargets)
                || ObjectUtil.ValidCollection(buildFrom.ReportStructures))
            {
                builtObj.MetadataStructureComponents = new MetadataStructureComponents();
                if (buildFrom.MetadataTargets != null)
                {
                    /* foreach */
                    foreach (IMetadataTarget currentMetadataTarget in buildFrom.MetadataTargets)
                    {
                        var metadataTarget = new MetadataTarget();
                        builtObj.MetadataStructureComponents.MetadataTarget.Add(metadataTarget);
                        this.AssembleMetadataTargetType(metadataTarget.Content, currentMetadataTarget);
                    }
                }

                if (buildFrom.ReportStructures != null)
                {
                    /* foreach */
                    foreach (IReportStructure currentBean in buildFrom.ReportStructures)
                    {
                        var reportStructure = new ReportStructure();
                        builtObj.MetadataStructureComponents.ReportStructure.Add(reportStructure);
                        this.AssembleReportStructure(reportStructure.Content, currentBean);
                    }
                }
            }

            return builtObj;
        }

        /// <summary>
        ///     The assemble constraint content target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleConstraintContentTarget(ConstraintContentTargetType type, IIdentifiableObject bean)
        {
            this.AssembleTarget<ConstraintRepresentationType, ConstraintTextFormatType>(
                type, 
                bean, 
                DataTypeConstants.AttachmentConstraintReference);
        }

        /// <summary>
        ///     The assemble data set target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleDataSetTarget(DataSetTargetType type, IDataSetTarget bean)
        {
            this.AssembleTarget<DataSetRepresentationType, DataSetTextFormatType>(
                type, 
                bean, 
                DataTypeConstants.DataSetReference);
        }

        /// <summary>
        ///     The assemble identifiable object target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleIdentifiableObjectTarget(IdentifiableObjectTargetType type, IIdentifiableTarget bean)
        {
            this._componentAssembler.AssembleComponent(type, bean);
            type.objectType = XmlobjectsEnumUtil.BuildV21(bean.ReferencedStructureType);
        }

        /// <summary>
        ///     The assemble key descriptor values target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleKeyDescriptorValuesTarget(
            KeyDescriptorValuesTargetType type, 
            IKeyDescriptorValuesTarget bean)
        {
            this.AssembleTarget<KeyDescriptorValuesRepresentationType, KeyDescriptorValuesTextFormatType>(
                type, 
                bean, 
                DataTypeConstants.KeyValues);
        }

        /// <summary>
        ///     The assemble metadata attributes.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleMetadataAttributes(MetadataAttributeType type, IMetadataAttributeObject bean)
        {
            this._componentAssembler.AssembleComponent(type, bean);
            if (bean.MinOccurs != null)
            {
                type.minOccurs = bean.MinOccurs.Value;
            }

            if (bean.MaxOccurs != null)
            {
                type.maxOccurs = bean.MaxOccurs.Value;
            }
            else
            {
                type.maxOccurs = "unbounded";
            }

            if (bean.Presentational.IsSet())
            {
                type.isPresentational = bean.Presentational.IsTrue;
            }

            if (bean.GetMetadataAttributes() != null)
            {
                this.AssembleMetadataAttributes(type, bean.GetMetadataAttributes());
            }
        }

        /// <summary>
        ///     The assemble metadata attributes.
        /// </summary>
        /// <param name="metadaAttributeType">
        ///     The metadata attribute type.
        /// </param>
        /// <param name="metadataAttributes">
        ///     The metadata attributes.
        /// </param>
        private void AssembleMetadataAttributes(
            MetadataAttributeType metadaAttributeType, 
            IEnumerable<IMetadataAttributeObject> metadataAttributes)
        {
            /* foreach */
            foreach (IMetadataAttributeObject currentMa in metadataAttributes)
            {
                var metadataAttribute = new MetadataAttribute();
                metadaAttributeType.MetadataAttribute.Add(metadataAttribute);
                this.AssembleMetadataAttributes(metadataAttribute.Content, currentMa);
            }
        }

        /// <summary>
        ///     The assemble metadata target type.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleMetadataTargetType(MetadataTargetType type, IMetadataTarget bean)
        {
            this.AssembleIdentifiable(type, bean);
            if (bean.DataSetTarget != null)
            {
                var content = new DataSetTargetType();
                type.DataSetTarget.Add(new DataSetTarget(content));
                this.AssembleDataSetTarget(content, bean.DataSetTarget);
            }

            if (bean.KeyDescriptorValuesTarget != null)
            {
                var content = new KeyDescriptorValuesTargetType();
                type.KeyDescriptorValuesTarget.Add(new KeyDescriptorValuesTarget(content));
                this.AssembleKeyDescriptorValuesTarget(content, bean.KeyDescriptorValuesTarget);
            }

            if (bean.ReportPeriodTarget != null)
            {
                var content = new ReportPeriodTargetType();
                type.ReportPeriodTarget.Add(new ReportPeriodTarget(content));
                this.AssembleReportPeriodTarget(content, bean.ReportPeriodTarget);
            }

            if (bean.ConstraintContentTarget != null)
            {
                var content = new ConstraintContentTargetType();
                type.ConstraintContentTarget.Add(new ConstraintContentTarget(content));
                this.AssembleConstraintContentTarget(content, bean.ConstraintContentTarget);
            }

            if (bean.IdentifiableTarget != null)
            {
                /* foreach */
                foreach (IIdentifiableTarget currentBean in bean.IdentifiableTarget)
                {
                    var content = new IdentifiableObjectTargetType();
                    type.IdentifiableObjectTarget.Add(new IdentifiableObjectTarget(content));
                    this.AssembleIdentifiableObjectTarget(content, currentBean);
                }
            }
        }

        /// <summary>
        ///     The assemble report period target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleReportPeriodTarget(ReportPeriodTargetType type, IReportPeriodTarget bean)
        {
            this.AssembleIdentifiable(type, bean);

            var reportPeriodRepresentationType = new ReportPeriodRepresentationType();
            type.LocalRepresentation = reportPeriodRepresentationType;
            TextFormatType textFormatType = reportPeriodRepresentationType.AddNewTextFormatType();
            if (bean.TextType != null)
            {
                textFormatType.textType = this._dataTypeBuilder.Build(bean.TextType);
            }

            if (bean.StartTime != null)
            {
                textFormatType.startTime = bean.StartTime.DateInSdmxFormat;
            }

            if (bean.EndTime != null)
            {
                textFormatType.endTime = bean.EndTime.DateInSdmxFormat;
            }
        }

        /// <summary>
        ///     The assemble report structure.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        private void AssembleReportStructure(ReportStructureType type, IReportStructure bean)
        {
            this.AssembleIdentifiable(type, bean);
            if (bean.MetadataAttributes != null)
            {
                /* foreach */
                foreach (IMetadataAttributeObject currentMa in bean.MetadataAttributes)
                {
                    var content = new MetadataAttributeType();
                    type.Component.Add(new MetadataAttribute(content));
                    this.AssembleMetadataAttributes(content, currentMa);
                }
            }

            if (bean.TargetMetadatas != null)
            {
                /* foreach */
                foreach (string metadataTarget in bean.TargetMetadatas)
                {
                    var localMetadataTargetReferenceType = new LocalMetadataTargetReferenceType();
                    type.MetadataTarget.Add(localMetadataTargetReferenceType);
                    localMetadataTargetReferenceType.SetTypedRef(new LocalMetadataTargetRefType { id = metadataTarget });
                }
            }
        }

        /// <summary>
        ///     Assemble target.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="bean">
        ///     The codelistRef.
        /// </param>
        /// <param name="dataType">
        ///     The <see cref="Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.DataType" /> value
        /// </param>
        /// <typeparam name="TR">
        ///     The local representation type
        /// </typeparam>
        /// <typeparam name="TT">
        ///     The TextFormatType type
        /// </typeparam>
        private void AssembleTarget<TR, TT>(ComponentType type, IIdentifiableObject bean, string dataType)
            where TR : RepresentationType, new() where TT : TextFormatType, new()
        {
            this.AssembleIdentifiable(type, bean);
            type.LocalRepresentation = new TR { TextFormat = new TT { textType = dataType } };
        }
    }
}