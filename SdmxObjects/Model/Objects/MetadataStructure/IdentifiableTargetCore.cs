// -----------------------------------------------------------------------
// <copyright file="IdentifiableTargetCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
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

    /// <summary>
    ///     The identifiable target core.
    /// </summary>
    [Serializable]
    public class IdentifiableTargetCore : ComponentCore, IIdentifiableTarget
    {
        /// <summary>
        ///     The referenced structure type.
        /// </summary>
        private SdmxStructureType referencedStructureType;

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
            this.referencedStructureType = itemMutableObject.ReferencedStructureType;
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
            this.referencedStructureType = XmlobjectsEnumUtil.GetSdmxStructureTypeV21(identifiableTargetType.objectType);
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
        ///     Gets the referenced structure type.
        /// </summary>
        public virtual SdmxStructureType ReferencedStructureType
        {
            get
            {
                return this.referencedStructureType;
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
            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IIdentifiableTarget)sdmxObject;
                if (this.referencedStructureType != that.ReferencedStructureType)
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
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
            string objIdEnum = XmlobjectsEnumUtil.BuildV21(this.referencedStructureType);
            this.referencedStructureType = XmlobjectsEnumUtil.GetSdmxStructureTypeV21(objIdEnum);

            if (this.LocalRepresentation == null)
            {
                // Create a Local Representation if one doesn't exist. The schema insists on there being an Identifiable Reference
                ITextFormatMutableObject textFormatMutable = new TextFormatMutableCore();
                textFormatMutable.TextType = TextType.GetFromEnum(TextEnumType.IdentifiableReference);
                IRepresentationMutableObject representationMutable = new RepresentationMutableCore();
                representationMutable.TextFormat = textFormatMutable;
                this.LocalRepresentation = new RepresentationCore(representationMutable, this);
                return;
            }

            if (this.LocalRepresentation.Representation == null)
            {
                // Create a local representation if one doesn't exist. The schema insists on there being an Identifiable Reference 
                if (this.LocalRepresentation == null || this.LocalRepresentation.TextFormat == null
                    || this.LocalRepresentation.TextFormat.TextType.EnumType != TextEnumType.IdentifiableReference)
                {
                    ITextFormatMutableObject textFormatMutable = new TextFormatMutableCore();
                    textFormatMutable.TextType = TextType.GetFromEnum(TextEnumType.IdentifiableReference);
                    IRepresentationMutableObject representationMutable = new RepresentationMutableCore();
                    representationMutable.TextFormat = textFormatMutable;
                    this.LocalRepresentation = new RepresentationCore(representationMutable, this);
                }
            }
            else
            {
                if (this.LocalRepresentation.TextFormat != null)
                {
                    throw new SdmxSemmanticException(
                        "Can not have both TextFormat and Representation set on IdentifiableObjectTarget");
                }
            }

            if (this.referencedStructureType == null)
            {
                throw new SdmxSemmanticException(
                    "Identifiable target is missing Target CategorisationStructure Type (objectType)");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}