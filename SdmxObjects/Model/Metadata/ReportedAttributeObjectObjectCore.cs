// -----------------------------------------------------------------------
// <copyright file="ReportedAttributeObjectObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Metadata
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The reported attributeObject object core.
    /// </summary>
    [Serializable]
    public class ReportedAttributeObjectObjectCore : SdmxObjectCore, IReportedAttributeObject
    {
        /// <summary>
        ///     The id.
        /// </summary>
        private readonly string _id;

        /// <summary>
        ///     The metadata text.
        /// </summary>
        private readonly IList<ITextTypeWrapper> _metadataText;

        /// <summary>
        ///     The reported attributeObject.
        /// </summary>
        private readonly IList<IReportedAttributeObject> _reportedAttribute;

        /// <summary>
        ///     The simple value.
        /// </summary>
        private readonly string _simpleValue;

        /// <summary>
        ///     The annotations.
        /// </summary>
        private readonly IList<IAnnotation> _annotations = new List<IAnnotation>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportedAttributeObjectObjectCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null" />.</exception>
        public ReportedAttributeObjectObjectCore(ISdmxObject parent, ReportedAttributeType type)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataReportAttribute), parent)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            this._metadataText = new List<ITextTypeWrapper>();
            this._reportedAttribute = new List<IReportedAttributeObject>();
            this._id = type.id;
            if (ObjectUtil.ValidCollection(type.StructuredText))
            {
                foreach (StructuredText text in type.StructuredText)
                {
                    this._metadataText.Add(new TextTypeWrapperImpl(text.Content, this));
                }
            }

            if (ObjectUtil.ValidCollection(type.Text))
            {
                foreach (Text text0 in type.Text)
                {
                    this._metadataText.Add(new TextTypeWrapperImpl(text0.Content, this));
                }
            }

            if (type.AttributeSet != null)
            {
                foreach (ReportedAttributeType currentType in type.AttributeSet.ReportedAttribute)
                {
                    this._reportedAttribute.Add(new ReportedAttributeObjectObjectCore(this, currentType));
                }
            }

            if (type.Annotations?.Annotation != null)
            {
                foreach (var itemAnnotation in type.Annotations.Annotation)
                {
                    var annType = new AnnotationType();
                    annType.AnnotationText = itemAnnotation.AnnotationText;
                    annType.AnnotationTitle = itemAnnotation.AnnotationTitle;
                    annType.AnnotationType1 = itemAnnotation.AnnotationType1;
                    annType.AnnotationURL = itemAnnotation.AnnotationURL;
                    annType.id = itemAnnotation.id;
                    this._annotations.Add(new AnnotationObjectCore(annType, null));
                }
            }

            this._simpleValue = type.value;
            this.Validate();
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public virtual string Id
        {
            get
            {
                return this._id;
            }
        }

        /// <summary>
        ///     Gets the metadata text.
        /// </summary>
        public virtual IList<ITextTypeWrapper> MetadataText
        {
            get
            {
                return new List<ITextTypeWrapper>(this._metadataText);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether presentational.
        /// </summary>
        public virtual bool Presentational
        {
            get
            {
                return this._metadataText.Count == 0;
            }
        }

        /// <summary>
        ///     Gets the reported attributes.
        /// </summary>
        public virtual IList<IReportedAttributeObject> ReportedAttributes
        {
            get
            {
                return new List<IReportedAttributeObject>(this._reportedAttribute);
            }
        }

        /// <summary>
        ///     Gets the simple value.
        /// </summary>
        public virtual string SimpleValue
        {
            get
            {
                return this._simpleValue;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">The sdmxObject.</param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                IReportedAttributeObject that = (IReportedAttributeObject)sdmxObject;
                if (!string.Equals(this._id, that.Id))
                {
                    return false;
                }

                if (!string.Equals(this._simpleValue, that.SimpleValue))
                {
                    return false;
                }

                if (!this.Equivalent(this._metadataText, that.MetadataText, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this._reportedAttribute, that.ReportedAttributes, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that);
            }

            return false;
        }

        /// <summary>
        ///     The has simple value.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasSimpleValue()
        {
            return this._simpleValue != null;
        }

        /// <summary>
        ///     Gets the internal composites.
        /// </summary>
        /// <returns>The set of SDMX objects</returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = new HashSet<ISdmxObject>();
            this.AddToCompositeSet(this._metadataText, composites);
            this.AddToCompositeSet(this._reportedAttribute, composites);
            return composites;
        }

        /// <summary>
        ///     Gets the annotaions.
        /// </summary>
        public virtual IList<IAnnotation> Annotations
        {
            get
            {
                return new List<IAnnotation>(this._annotations);
            }
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(this._id))
            {
                throw new SdmxSemmanticException("Metadata Reported Attribute must have an Id");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ////////////VALIDATE                             //////////////////////////////////////////////////
    }
}