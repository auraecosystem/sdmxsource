// -----------------------------------------------------------------------
// <copyright file="ComplexAnnotationReferenceCore.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex annotation reference.
    /// </summary>
    [Serializable]
    public class ComplexAnnotationReferenceCore : IComplexAnnotationReference
    {
        /// <summary>
        ///     The text ref.
        /// </summary>
        private readonly IComplexTextReference _textRef;

        /// <summary>
        ///     The title ref.
        /// </summary>
        private readonly IComplexTextReference _titleRef;

        /// <summary>
        ///     The type ref.
        /// </summary>
        private readonly IComplexTextReference _typeRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexAnnotationReferenceCore" /> class.
        /// </summary>
        /// <param name="typeRef">
        ///     The type ref.
        /// </param>
        /// <param name="titleRef">
        ///     The title ref.
        /// </param>
        /// <param name="textRef">
        ///     The text ref.
        /// </param>
        public ComplexAnnotationReferenceCore(
            IComplexTextReference typeRef, 
            IComplexTextReference titleRef, 
            IComplexTextReference textRef)
        {
            this._typeRef = typeRef;
            this._titleRef = titleRef;
            this._textRef = textRef;
        }

        /// <summary>
        ///     Gets the text reference.
        /// </summary>
        public virtual IComplexTextReference TextReference
        {
            get
            {
                return this._textRef;
            }
        }

        /// <summary>
        ///     Gets the title reference.
        /// </summary>
        public virtual IComplexTextReference TitleReference
        {
            get
            {
                return this._titleRef;
            }
        }

        /// <summary>
        ///     Gets the type reference.
        /// </summary>
        public virtual IComplexTextReference TypeReference
        {
            get
            {
                return this._typeRef;
            }
        }
    }
}