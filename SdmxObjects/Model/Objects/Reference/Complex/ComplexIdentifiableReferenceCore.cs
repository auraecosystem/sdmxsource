// -----------------------------------------------------------------------
// <copyright file="ComplexIdentifiableReferenceCore.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex identifiable reference.
    /// </summary>
    [Serializable]
    public class ComplexIdentifiableReferenceCore : ComplexNameableReferenceCore, IComplexIdentifiableReferenceObject
    {
        /// <summary>
        ///     The child reference.
        /// </summary>
        private readonly IComplexIdentifiableReferenceObject _childReference;

        /// <summary>
        ///     The id.
        /// </summary>
        private readonly IComplexTextReference _id;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexIdentifiableReferenceCore" /> class.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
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
        /// <param name="childReference">
        ///     The child reference.
        /// </param>
        public ComplexIdentifiableReferenceCore(
            IComplexTextReference id, 
            SdmxStructureType structureType, 
            IComplexAnnotationReference annotationRef, 
            IComplexTextReference nameRef, 
            IComplexTextReference descriptionRef, 
            IComplexIdentifiableReferenceObject childReference)
            : base(structureType, annotationRef, nameRef, descriptionRef)
        {
            this._id = id;
            this._childReference = childReference;
        }

        /// <summary>
        ///     Gets the child reference.
        /// </summary>
        public virtual IComplexIdentifiableReferenceObject ChildReference
        {
            get
            {
                return _childReference;
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public virtual IComplexTextReference Id
        {
            get
            {
                return _id;
            }
        }
    }
}