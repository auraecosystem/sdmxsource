// -----------------------------------------------------------------------
// <copyright file="IdentifiableTargetCore.cs" company="EUROSTAT">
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

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    /// <summary>
    ///     The identifiable target core.
    /// </summary>
    public class IdentifiableTargetCore : ComponentCore, IIdentifiableTarget
    {
        /// <summary>
        ///     The referenced structure type.
        /// </summary>
        private SdmxStructureType _referencedStructureType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableTargetCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public IdentifiableTargetCore(IIdentifiableTargetMutableObject itemMutableObject, IMetadataTarget parent)
            : base(itemMutableObject, parent, false)
        {
            _referencedStructureType = itemMutableObject.ReferencedStructureType;
            try
            {
                Validate();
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
        ///     Initializes a new instance of the <see cref="IdentifiableTargetCore" /> class.
        /// </summary>
        /// <param name="identifiableTargetType">
        ///     The identifiable target type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        protected internal IdentifiableTargetCore(
            IdentifiableObjectTargetType identifiableTargetType, 
            IMetadataTarget parent)
            : base(
                identifiableTargetType, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.IdentifiableObjectTarget), 
                parent, 
                false)
        {
            _referencedStructureType = XmlobjectsEnumUtil.GetSdmxStructureTypeV21(identifiableTargetType.objectType);
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        /// <summary>
        ///     Gets the referenced structure type.
        /// </summary>
        public virtual SdmxStructureType ReferencedStructureType
        {
            get
            {
                return _referencedStructureType;
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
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
            if (sdmxObject != null && sdmxObject.StructureType == StructureType)
            {
                var that = (IIdentifiableTarget)sdmxObject;
                if (_referencedStructureType != that.ReferencedStructureType)
                {
                    return false;
                }

                return DeepEqualsComponent(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            // Sanity Check, make sure we can build both ways
            string objIdEnum = XmlobjectsEnumUtil.BuildV21(_referencedStructureType);
            _referencedStructureType = XmlobjectsEnumUtil.GetSdmxStructureTypeV21(objIdEnum);

            if (LocalRepresentation == null)
            {
                // Create a Local Representation if one doesn't exist. The schema insists on there being an Identifiable Reference
                ITextFormatMutableObject textFormatMutable = new TextFormatMutableCore();
                textFormatMutable.TextType = TextType.GetFromEnum(TextEnumType.IdentifiableReference);
                IRepresentationMutableObject representationMutable = new RepresentationMutableCore();
                representationMutable.TextFormat = textFormatMutable;
                LocalRepresentation = new RepresentationCore(representationMutable, this);
                return;
            }

            if (LocalRepresentation.Representation == null)
            {
                // Create a local representation if one doesn't exist. The schema insists on there being an Identifiable Reference 
                if (LocalRepresentation == null || LocalRepresentation.TextFormat == null
                    || LocalRepresentation.TextFormat.TextType.EnumType != TextEnumType.IdentifiableReference)
                {
                    ITextFormatMutableObject textFormatMutable = new TextFormatMutableCore();
                    textFormatMutable.TextType = TextType.GetFromEnum(TextEnumType.IdentifiableReference);
                    IRepresentationMutableObject representationMutable = new RepresentationMutableCore();
                    representationMutable.TextFormat = textFormatMutable;
                    LocalRepresentation = new RepresentationCore(representationMutable, this);
                }
            }
            else
            {
                if (LocalRepresentation.TextFormat != null)
                {
                    throw new SdmxSemmanticException(
                        "Can not have both TextFormat and Representation set on IdentifiableObjectTarget");
                }
            }

            if (_referencedStructureType == null)
            {
                throw new SdmxSemmanticException(
                    "Identifiable target is missing Target CategorisationStructure Type (objectType)");
            }
        }

        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}