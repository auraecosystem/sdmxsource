// -----------------------------------------------------------------------
// <copyright file="RepresentationCore.cs" company="EUROSTAT">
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
using System;
using System.Collections.Generic;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;

using TextFormatType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.TextFormatType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    /// <summary>
    ///     The representation core.
    /// </summary>
    [Serializable]
    public class RepresentationCore : SdmxStructureCore, IRepresentation
    {
        /// <summary>
        ///     The _local representation.
        /// </summary>
        private static readonly SdmxStructureType _localRepresentation =
            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.LocalRepresentation);

        /// <summary>
        ///     The representation ref.
        /// </summary>
        private readonly ICrossReference _representation;

        /// <summary>
        ///     The text format.
        /// </summary>
        private readonly ITextFormat _textFormat;

        /// <summary>
        ///     The minOccurs
        /// </summary>
        private readonly int? _minOccurs;
        
        /// <summary>
        ///     The maxOccurs
        /// </summary>
        private IOccurenceObject _maxOccurs;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationCore" /> class.
        /// </summary>
        /// <param name="representationMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="representationMutableObject"/> is <see langword="null" />.</exception>
        public RepresentationCore(IRepresentationMutableObject representationMutableObject, IIdentifiableObject parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.LocalRepresentation), parent)
        {
            if (representationMutableObject == null)
            {
                throw new ArgumentNullException("representationMutableObject");
            }

            if (representationMutableObject.TextFormat != null)
            {
                _textFormat = new TextFormatObjectCore(representationMutableObject.TextFormat, this);
            }

            if (representationMutableObject.Representation != null)
            {
                _representation = new CrossReferenceImpl(this, representationMutableObject.Representation);
            }

            if (representationMutableObject.MinOccurs.HasValue)
            {
                var minOccursValue = representationMutableObject.MinOccurs.Value;
                if (minOccursValue < 0)
                {
                    _minOccurs = null;
                }
                else
                {
                    _minOccurs = minOccursValue;
                }
            }
            else
            {
                _minOccurs = null;
            }


            _maxOccurs = representationMutableObject.MaxOccurs;

            if (!(parent is IMetadataAttributeObject) && _representation == null
                && _textFormat == null
                && (_minOccurs != null || _maxOccurs != null) )
            {
                ITextFormatMutableObject impliedTextFormat = new TextFormatMutableCore();
                impliedTextFormat.TextType = Api.Constants.TextType.GetFromEnum(TextEnumType.String);
                _textFormat = new TextFormatObjectCore(impliedTextFormat, this);
            }


            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationCore" /> class.
        /// </summary>
        /// <param name="conceptRepresentation">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="conceptRepresentation"/> is <see langword="null" />.</exception>
        public RepresentationCore(ConceptRepresentation conceptRepresentation, IIdentifiableObject parent)
            : base(_localRepresentation, parent)
        {
            if (conceptRepresentation == null)
            {
                throw new ArgumentNullException("conceptRepresentation");
            }

            if (conceptRepresentation.TextFormat != null)
            {
                _textFormat = new TextFormatObjectCore(conceptRepresentation.TextFormat, this);
            }

            if (conceptRepresentation.Enumeration != null)
            {
                _representation = RefUtil.CreateReference(this, conceptRepresentation.Enumeration);
                if (conceptRepresentation.EnumerationFormat != null)
                {
                    _textFormat = new TextFormatObjectCore(conceptRepresentation.EnumerationFormat, this);
                }
            }

            Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationCore" /> class.
        /// </summary>
        /// <param name="representationType">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="representationType"/> is <see langword="null" />.</exception>
        public RepresentationCore(RepresentationType representationType, IIdentifiableObject parent)
            : base(_localRepresentation, parent)
        {
            if (representationType == null)
            {
                throw new ArgumentNullException("representationType");
            }

            if (representationType.TextFormat != null)
            {
                _textFormat = new TextFormatObjectCore(representationType.TextFormat, this);
            }

            ItemSchemeReferenceBaseType reference;
            if (representationType.CodelistEnumeration != null)
            {
                reference = representationType.CodelistEnumeration;
            }
            else
            {
                reference = representationType.ConceptSchemeEnumeration;
            }

            if (reference != null)
            {
                _representation = RefUtil.CreateReference(this, reference);
                if (representationType.EnumerationFormat != null)
                {
                    _textFormat = new TextFormatObjectCore(representationType.EnumerationFormat, this);
                }
            }

            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationCore" /> class.
        /// </summary>
        /// <param name="textFormat0">
        ///     The text format 0.
        /// </param>
        /// <param name="codelistAgency">
        ///     The codelist agency.
        /// </param>
        /// <param name="codelistId">
        ///     The codelist id.
        /// </param>
        /// <param name="codelistVersion">
        ///     The codelist version.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        public RepresentationCore(
            TextFormatType textFormat0, 
            string codelistAgency, 
            string codelistId, 
            string codelistVersion, 
            IIdentifiableObject parent)
            : base(_localRepresentation, parent)
        {
            if (textFormat0 != null)
            {
                _textFormat = new TextFormatObjectCore(textFormat0, this);
            }

            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (ObjectUtil.ValidOneString(codelistAgency, codelistId, codelistVersion))
            {
                if (string.IsNullOrWhiteSpace(codelistAgency))
                {
                    codelistAgency = MaintainableParent.AgencyId;
                }

                SdmxStructureType structureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList);
                if (parent.MaintainableParent is ICrossSectionalDataStructureObject)
                {
                    var dimension = parent as IDimension;
                    if (dimension != null)
                    {
                        if (dimension.MeasureDimension)
                        {
                            structureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme);
                        }
                    }
                }

                _representation = new CrossReferenceImpl(
                    this, 
                    codelistAgency, 
                    codelistId, 
                    codelistVersion, 
                    structureType);
            }

            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationCore" /> class.
        /// </summary>
        /// <param name="codelistId">
        ///     The codelist id.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected internal RepresentationCore(string codelistId, IIdentifiableObject parent)
            : base(_localRepresentation, parent)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (!string.IsNullOrWhiteSpace(codelistId))
            {
                _representation = new CrossReferenceImpl(
                    this, 
                    parent.MaintainableParent.AgencyId, 
                    codelistId, 
                    null, 
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList));
            }

            Validate();
        }

        /// <summary>
        ///     Gets the representation ref.
        /// </summary>
        public virtual ICrossReference Representation
        {
            get
            {
                return _representation;
            }
        }

        /// <summary>
        ///     Gets the text format.
        /// </summary>
        public virtual ITextFormat TextFormat
        {
            get
            {
                return _textFormat;
            }
        }

        /// <inheritdoc/>
        public int? MinOccurs => _minOccurs;

        /// <inheritdoc/>
        public IOccurenceObject MaxOccurs => _maxOccurs;

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diff"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties,IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (IRepresentation)sdmxObject;
                bool returnVal = true;
                if (!Equivalent(_representation, that.Representation, "Representation", diff))
                {
                    returnVal = false;
                }
                if (!Equivalent(_textFormat, that.TextFormat, includeFinalProperties,diff))
                {
                    returnVal = false;
                }
                if (!Nullable<int>.Equals(_minOccurs, that.MinOccurs))
                {
                    diff.AddDiff(this, "MinOccurs", _minOccurs, that.MinOccurs);
                    return false;
                }

                var maxOccurs = true;
                if (_maxOccurs == null)
                {
                    if (that.MaxOccurs != null)
                    {
                        maxOccurs = false;
                    }
                }
                else if (that.MaxOccurs == null)
                {
                    maxOccurs = false;
                }
                else if (_maxOccurs.IsUnbounded)
                {
                    if (!that.MaxOccurs.IsUnbounded)
                    {
                        maxOccurs = false;
                    }
                } 
                else if (that.MaxOccurs.IsUnbounded)
                {
                    maxOccurs = false;
                }
                else if (that.MaxOccurs.Occurrences != _maxOccurs.Occurrences) 
                {
                    maxOccurs = false;
                }

                if (!maxOccurs)
                {
                    diff.AddDiff(this, "MaxOccurs", _maxOccurs, that.MaxOccurs);
                }

                return returnVal && maxOccurs; 
            }

            return false;
        }

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        /// <returns>Composites set</returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            AddToCompositeSet(_textFormat, composites);
            return composites;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (_representation == null && _textFormat == null)
            {
                throw new SdmxSemmanticException("Representation must have a codelist reference or text format");
            }

            if (_maxOccurs == null)
            {
                _maxOccurs = FiniteOccurenceObjectCore.DefaultValue;
            }

            if (!_maxOccurs.IsUnbounded && _minOccurs > _maxOccurs.Occurrences)
            {
                throw new SdmxSemmanticException("minOccurs cannot be larger than maxOccurs");
            }

            if (_minOccurs > 1 || _maxOccurs.IsUnbounded || _maxOccurs.Occurrences > 1)
            {
                if (!(Parent is IMeasure) && !(Parent is IAttributeObject))
                {
                    throw new SdmxSemmanticException("Array values supported only on Measure/Data Attributes");
                }
            }
        }
    }
}