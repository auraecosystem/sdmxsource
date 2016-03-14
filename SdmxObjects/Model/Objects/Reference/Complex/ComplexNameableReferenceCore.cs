// -----------------------------------------------------------------------
// <copyright file="ComplexNameableReferenceCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex nameable reference.
    /// </summary>
    [Serializable]
    public class ComplexNameableReferenceCore : IComplexNameableReference
    {
        /// ///
        /// <summary>
        ///     The annotation ref.
        /// </summary>
        private readonly IComplexAnnotationReference _annotationRef;

        /// <summary>
        ///     The description ref.
        /// </summary>
        private readonly IComplexTextReference _descriptionRef;

        /// <summary>
        ///     The name ref.
        /// </summary>
        private readonly IComplexTextReference _nameRef;

        /// <summary>
        ///     The structure type ref.
        /// </summary>
        private readonly SdmxStructureType _structureType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexNameableReferenceCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="annotationRef">
        ///     The annotation ref.
        /// </param>
        /// <param name="nameRef">
        ///     The name ref.
        /// </param>
        /// <param name="descriptionRef">
        ///     The description ref.
        /// </param>
        public ComplexNameableReferenceCore(
            SdmxStructureType structureType, 
            IComplexAnnotationReference annotationRef, 
            IComplexTextReference nameRef, 
            IComplexTextReference descriptionRef)
        {
            if (structureType == null)
            {
                throw new SdmxSemmanticException("Null structure type provided for reference in query.");
            }

            this._structureType = structureType;
            if (annotationRef != null)
            {
                this._annotationRef = annotationRef;
            }

            if (nameRef != null)
            {
                this._nameRef = nameRef;
            }

            if (descriptionRef != null)
            {
                this._descriptionRef = descriptionRef;
            }
        }

        /// <summary>
        ///     Gets the annotation reference.
        /// </summary>
        public virtual IComplexAnnotationReference AnnotationReference
        {
            get
            {
                return this._annotationRef;
            }
        }

        /// <summary>
        ///     Gets the description reference.
        /// </summary>
        public virtual IComplexTextReference DescriptionReference
        {
            get
            {
                return this._descriptionRef;
            }
        }

        /// <summary>
        ///     Gets the name reference.
        /// </summary>
        public virtual IComplexTextReference NameReference
        {
            get
            {
                return this._nameRef;
            }
        }

        /// <summary>
        ///     Gets the referenced structure type.
        /// </summary>
        public virtual SdmxStructureType ReferencedStructureType
        {
            get
            {
                return this._structureType;
            }
        }
    }
}