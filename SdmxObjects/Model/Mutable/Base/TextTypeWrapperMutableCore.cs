// -----------------------------------------------------------------------
// <copyright file="TextTypeWrapperMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The text type wrapper mutable core.
    /// </summary>
    [Serializable]
    public class TextTypeWrapperMutableCore : MutableCore, ITextTypeWrapperMutableObject
    {
        /// <summary>
        ///     The locale.
        /// </summary>
        private string locale;

        /// <summary>
        ///     The valueren.
        /// </summary>
        private string valueren;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        public TextTypeWrapperMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TextType))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextTypeWrapperMutableCore"/> class.
        /// </summary>
        /// <param name="locale">The locale.</param>
        /// <param name="value">The value.</param>
        public TextTypeWrapperMutableCore(string locale, string value)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TextType))
        {
            this.locale = locale;
            this.valueren = value;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        /// <param name="textType">
        ///     The text type.
        /// </param>
        public TextTypeWrapperMutableCore(ITextTypeWrapper textType)
            : base(textType)
        {
            this.locale = textType.Locale;
            this.valueren = textType.Value;
        }

        /// <summary>
        ///     Gets or sets the locale.
        /// </summary>
        public virtual string Locale
        {
            get
            {
                return this.locale;
            }

            set
            {
                this.locale = value;
            }
        }

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        public virtual string Value
        {
            get
            {
                return this.valueren;
            }

            set
            {
                this.valueren = value;
            }
        }
    }
}