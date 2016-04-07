// -----------------------------------------------------------------------
// <copyright file="MetadataTargetCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The metadata target core.
    /// </summary>
    [Serializable]
    public class MetadataTargetCore : IdentifiableCore, IMetadataTarget
    {
        /// <summary>
        ///     The identifiable target.
        /// </summary>
        private readonly IList<IIdentifiableTarget> _identifiableTarget = new List<IIdentifiableTarget>();

        /// <summary>
        ///     The iconstraint content target.
        /// </summary>
        private readonly IConstraintContentTarget _constraintContentTarget;

        /// <summary>
        ///     The idata set target.
        /// </summary>
        private readonly IDataSetTarget _dataSetTarget;

        /// <summary>
        ///     The ikey descriptor values target.
        /// </summary>
        private readonly IKeyDescriptorValuesTarget _keyDescriptorValuesTarget;

        /// <summary>
        ///     The ireport period target.
        /// </summary>
        private readonly IReportPeriodTarget _reportPeriodTarget;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.Throws Validate exception.
        /// </exception>
        public MetadataTargetCore(IIdentifiableObject parent, IMetadataTargetMutableObject itemMutableObject)
            : base(itemMutableObject, parent)
        {
            if (itemMutableObject.ConstraintContentTarget != null)
            {
                this._constraintContentTarget = new ConstraintContentTargetCore(
                    this, 
                    itemMutableObject.ConstraintContentTarget);
            }

            if (itemMutableObject.KeyDescriptorValuesTarget != null)
            {
                this._keyDescriptorValuesTarget = new KeyDescriptorValuesTargetCore(
                    this, 
                    itemMutableObject.KeyDescriptorValuesTarget);
            }

            if (itemMutableObject.DataSetTarget != null)
            {
                this._dataSetTarget = new DataSetTargetCore(itemMutableObject.DataSetTarget, this);
            }

            if (itemMutableObject.ReportPeriodTarget != null)
            {
                this._reportPeriodTarget = new ReportPeriodTargetCore(this, itemMutableObject.ReportPeriodTarget);
            }

            if (itemMutableObject.IdentifiableTarget != null)
            {
                foreach (IIdentifiableTargetMutableObject identifiableTargetMutableObject in
                    itemMutableObject.IdentifiableTarget)
                {
                    this._identifiableTarget.Add(new IdentifiableTargetCore(identifiableTargetMutableObject, this));
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetCore" /> class.
        /// </summary>
        /// <param name="metadataTarget">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        protected internal MetadataTargetCore(
            MetadataTargetType metadataTarget, 
            IMetadataStructureDefinitionObject parent)
            : base(metadataTarget, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTarget), parent)
        {
            if (ObjectUtil.ValidCollection(metadataTarget.KeyDescriptorValuesTarget))
            {
                if (metadataTarget.KeyDescriptorValuesTarget.Count > 1)
                {
                    throw new SdmxSemmanticException(
                        "Metadata Target can not have more then one KeyDescriptorValuesTarget");
                }

                this._keyDescriptorValuesTarget =
                    new KeyDescriptorValuesTargetCore(metadataTarget.KeyDescriptorValuesTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.DataSetTarget))
            {
                if (metadataTarget.DataSetTarget.Count > 1)
                {
                    throw new SdmxSemmanticException("Metadata Target can not have more then one DataSetTarget");
                }

                this._dataSetTarget = new DataSetTargetCore(metadataTarget.DataSetTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.ReportPeriodTarget))
            {
                if (metadataTarget.ReportPeriodTarget.Count > 1)
                {
                    throw new SdmxSemmanticException("Metadata Target can not have more then one ReportPeriodTarget");
                }

                this._reportPeriodTarget = new ReportPeriodTargetCore(metadataTarget.ReportPeriodTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.ConstraintContentTarget))
            {
                if (metadataTarget.DataSetTarget.Count > 1)
                {
                    throw new SdmxSemmanticException(
                        "Metadata Target can not have more then one ConstraintContentTarget");
                }

                this._constraintContentTarget =
                    new ConstraintContentTargetCore(metadataTarget.ConstraintContentTarget[0].Content, this);
            }

            if (metadataTarget.IdentifiableObjectTarget != null)
            {
                foreach (IdentifiableObjectTarget currentTarget in metadataTarget.IdentifiableObjectTarget)
                {
                    this._identifiableTarget.Add(new IdentifiableTargetCore(currentTarget.Content, this));
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetCore" /> class.
        /// </summary>
        /// <param name="fullTarget">The SDMX v2.0 full target identifier.</param>
        /// <param name="parent">The parent.</param>
        protected internal MetadataTargetCore(
            FullTargetIdentifierType fullTarget, 
            IMetadataStructureDefinitionObject parent)
            : base(
                SdmxStructureType.GetFromEnum(
                SdmxStructureEnumType.MetadataTarget), 
                fullTarget.PassNoNull("fullTarget").id, 
                fullTarget.PassNoNull("fullTarget").uri, 
                fullTarget.PassNoNull("fullTarget").Annotations, 
                parent)
        {
            if (fullTarget == null)
            {
                throw new ArgumentNullException("fullTarget");
            }

            if (fullTarget.IdentifierComponent != null)
            {
                foreach (var currentIdentifier in fullTarget.IdentifierComponent)
                {
                    var identifiableTarget = new IdentifiableTargetMutableCore
                                                 {
                                                     Id = currentIdentifier.id, 
                                                     Uri = currentIdentifier.uri
                                                 };
                    if (currentIdentifier.Annotations != null && currentIdentifier.Annotations.Annotation != null)
                    {
                        foreach (var annotationType in currentIdentifier.Annotations.Annotation)
                        {
                            var annotation = new AnnotationMutableCore
                                                 {
                                                     Title = annotationType.AnnotationTitle, 
                                                     Type = annotationType.AnnotationType1, 
                                                     Uri = annotationType.AnnotationURL
                                                 };
                            foreach (var textType in annotationType.AnnotationText)
                            {
                                annotation.AddText(textType.lang, textType.TypedValue);
                            }

                            identifiableTarget.AddAnnotation(annotation);
                        }
                    }

                    if (currentIdentifier.RepresentationScheme != null)
                    {
                        var id = currentIdentifier.RepresentationScheme.representationScheme;
                        var agency = currentIdentifier.RepresentationScheme.representationSchemeAgency;
                        var schemaType =
                            XmlobjectsEnumUtil.GetSdmxStructureTypeFromRepresentationSchemeTypeV20(
                                currentIdentifier.RepresentationScheme.representationSchemeType1);

                        // Only on .NET
                        var version = currentIdentifier.RepresentationScheme.RepresentationSchemeVersionEstat
                                      ?? MaintainableObject.DefaultVersion;

                        var representation = new RepresentationMutableCore();
                        var representationRef =
                            new StructureReferenceImpl(new MaintainableRefObjectImpl(agency, id, version), schemaType);
                        representation.Representation = representationRef;
                        identifiableTarget.Representation = representation;
                    }

                    if (currentIdentifier.TargetObjectClass != null)
                    {
                        identifiableTarget.ReferencedStructureType =
                            XmlobjectsEnumUtil.GetSdmxStructureType(currentIdentifier.TargetObjectClass);
                    }

                    this._identifiableTarget.Add(new IdentifiableTargetCore(identifiableTarget, this));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetCore" /> class.
        /// </summary>
        /// <param name="partialTarget">The partial target.</param>
        /// <param name="fullTarget">The full target.</param>
        /// <param name="parent">The parent.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Partial Target references undefined IdentifierComponentRef ' + identifierRef +
        ///     '
        /// </exception>
        protected internal MetadataTargetCore(
            PartialTargetIdentifierType partialTarget, 
            IMetadataTarget fullTarget, 
            MetadataStructureDefinitionObjectCore parent)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTarget), 
                partialTarget.PassNoNull("partialTarget").id, 
                partialTarget.PassNoNull("partialTarget").uri, 
                partialTarget.PassNoNull("partialTarget").Annotations, 
                parent)
        {
            if (partialTarget == null)
            {
                throw new ArgumentNullException("partialTarget");
            }

            if (fullTarget == null)
            {
                throw new ArgumentNullException("fullTarget");
            }

            if (partialTarget.IdentifierComponentRef != null)
            {
                foreach (var identifierRef in partialTarget.IdentifierComponentRef)
                {
                    if (!string.IsNullOrWhiteSpace(identifierRef))
                    {
                        var identifiableTarget =
                            fullTarget.IdentifiableTarget.FirstOrDefault(
                                target => string.Equals(target.Id, identifierRef));
                        if (identifiableTarget == null)
                        {
                            throw new SdmxSemmanticException(
                                "Partial Target references undefined IdentifierComponentRef '" + identifierRef + "'");
                        }

                        this._identifiableTarget.Add(
                            new IdentifiableTargetCore(new IdentifiableTargetMutableCore(identifiableTarget), this));
                    }
                }
            }
        }

        /// <summary>
        ///     Gets the constraint content target.
        /// </summary>
        public virtual IConstraintContentTarget ConstraintContentTarget
        {
            get
            {
                return this._constraintContentTarget;
            }
        }

        /// <summary>
        ///     Gets the data set target.
        /// </summary>
        public virtual IDataSetTarget DataSetTarget
        {
            get
            {
                return this._dataSetTarget;
            }
        }

        /// <summary>
        ///     Gets the identifiable target.
        /// </summary>
        public virtual IList<IIdentifiableTarget> IdentifiableTarget
        {
            get
            {
                return new List<IIdentifiableTarget>(this._identifiableTarget);
            }
        }

        /// <summary>
        ///     Gets the key descriptor values target.
        /// </summary>
        public virtual IKeyDescriptorValuesTarget KeyDescriptorValuesTarget
        {
            get
            {
                return this._keyDescriptorValuesTarget;
            }
        }

        /// <summary>
        ///     Gets the report period target.
        /// </summary>
        public virtual IReportPeriodTarget ReportPeriodTarget
        {
            get
            {
                return this._reportPeriodTarget;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject != null && sdmxObject.StructureType == this.StructureType)
            {
                var that = (IMetadataTarget)sdmxObject;
                if (!this.Equivalent(this._constraintContentTarget, that.ConstraintContentTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this._dataSetTarget, that.DataSetTarget, includeFinalProperties))
                {
                    return false;
                }

                if (
                    !this.Equivalent(
                        this._keyDescriptorValuesTarget, 
                        that.KeyDescriptorValuesTarget, 
                        includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this._reportPeriodTarget, that.ReportPeriodTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this._identifiableTarget, that.IdentifiableTarget, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsIdentifiable(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     Get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(this._constraintContentTarget, composites);
            this.AddToCompositeSet(this._dataSetTarget, composites);
            this.AddToCompositeSet(this._keyDescriptorValuesTarget, composites);
            this.AddToCompositeSet(this._reportPeriodTarget, composites);
            this.AddToCompositeSet(this._identifiableTarget, composites);
            return composites;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (this._keyDescriptorValuesTarget == null && this._dataSetTarget == null && this._reportPeriodTarget == null
                && this._constraintContentTarget == null && !ObjectUtil.ValidCollection(this._identifiableTarget))
            {
                throw new SdmxSemmanticException(
                    "Metadata Target must provide at least one target (key descriptor values, dataset, constraint content, report period, or identifiable object)");
            }

            foreach (IIdentifiableTarget currentTarget in this._identifiableTarget)
            {
                string currentTargetId = currentTarget.Id;
                if (this._constraintContentTarget != null)
                {
                    if (currentTargetId.Equals(this._constraintContentTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the ConstraintContentTarget Id: "
                            + this._constraintContentTarget.Id);
                    }
                }

                if (this._dataSetTarget != null)
                {
                    if (currentTargetId.Equals(this._dataSetTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the DataSetTarget Id: "
                            + this._dataSetTarget.Id);
                    }
                }

                if (this._keyDescriptorValuesTarget != null)
                {
                    if (currentTargetId.Equals(this._keyDescriptorValuesTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the KeyDescriptorValuesTarget Id: "
                            + this._keyDescriptorValuesTarget.Id);
                    }
                }

                if (this._reportPeriodTarget != null)
                {
                    if (currentTargetId.Equals(this._reportPeriodTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the ReportPeriodTarget Id: "
                            + this._reportPeriodTarget.Id);
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////    
    }
}