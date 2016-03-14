// -----------------------------------------------------------------------
// <copyright file="ComplexTextReferenceCore.cs" company="EUROSTAT">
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
    ///     The complex annotation reference.
    /// </summary>
    [Serializable]
    public class ComplexTextReferenceCore : IComplexTextReference
    {
        /// <summary>
        ///     The lang.
        /// </summary>
        private readonly string _lang;

        /// <summary>
        ///     The operator.
        /// </summary>
        private readonly TextSearch _operator;

        /// <summary>
        ///     The search param.
        /// </summary>
        private readonly string _searchParam;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexTextReferenceCore" /> class.
        /// </summary>
        /// <param name="lang">
        ///     The lang.
        /// </param>
        /// <param name="_operator">
        ///     The operator.
        /// </param>
        /// <param name="searchParam">
        ///     The search param.
        /// </param>
        public ComplexTextReferenceCore(string lang, TextSearch _operator, string searchParam)
        {
            this._lang = lang;

            if (_operator == null)
            {
                this._operator = TextSearch.GetFromEnum(TextSearchEnumType.Equal);
            }
            else
            {
                this._operator = _operator;
            }

            if (string.IsNullOrEmpty(searchParam))
            {
                throw new SdmxSemmanticException("Not provided text to search for. It should not be null or empty.");
            }

            this._searchParam = searchParam;
        }

        /// <summary>
        ///     Gets the language.
        /// </summary>
        public virtual string Language
        {
            get
            {
                return this._lang;
            }
        }

        /// <summary>
        ///     Gets the operator.
        /// </summary>
        public virtual TextSearch Operator
        {
            get
            {
                return this._operator;
            }
        }

        /// <summary>
        ///     Gets the search parameter.
        /// </summary>
        public virtual string SearchParameter
        {
            get
            {
                return this._searchParam;
            }
        }
    }
}