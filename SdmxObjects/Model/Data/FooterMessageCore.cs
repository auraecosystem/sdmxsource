// -----------------------------------------------------------------------
// <copyright file="FooterMessageCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// The footer message core
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.IFooterMessage" />
    public class FooterMessageCore : IFooterMessage
    {
        /// <summary>
        /// The _code
        /// </summary>
        private readonly string _code;

        /// <summary>
        /// The _footer text
        /// </summary>
        private readonly IList<ITextTypeWrapper> _footerText;

        /// <summary>
        /// The _severity
        /// </summary>
        private readonly Severity _severity;

        /// <summary>
        /// Initializes a new instance of the <see cref="FooterMessageCore"/> class.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="severity">The severity.</param>
        /// <param name="textType">Type of the text.</param>
        /// <exception cref="ArgumentException">
        /// FooterMessage - Code is mandatory
        /// or
        /// FooterMessage - At least on e text is required
        /// </exception>
        public FooterMessageCore(string code, Severity severity, ITextTypeWrapper textType)
        {
            this._code = code;
            this._severity = severity;
            if (code == null)
            {
                throw new ArgumentException("FooterMessage - Code is mandatory");
            }

            if (textType == null)
            {
                throw new ArgumentException("FooterMessage - At least on e text is required");
            }

            this._footerText = new List<ITextTypeWrapper>();
            this._footerText.Add(textType);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FooterMessageCore"/> class.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="severity">The severity.</param>
        /// <param name="textType">Type of the text.</param>
        /// <exception cref="ArgumentException">
        /// FooterMessage - Code is mandatory
        /// or
        /// FooterMessage - At least on e text is required
        /// </exception>
        public FooterMessageCore(string code, Severity severity, IList<ITextTypeWrapper> textType)
        {
            this._code = code;
            this._severity = severity;
            this._footerText = textType;
            if (code == null)
            {
                throw new ArgumentException("FooterMessage - Code is mandatory");
            }

            if (textType == null || textType.Count == 0)
            {
                throw new ArgumentException("FooterMessage - At least on e text is required");
            }
        }

        /// <summary>
        /// Gets the code. Mandatory Field - use to describe the error/warning
        /// </summary>
        public string Code
        {
            get
            {
                return this._code;
            }
        }

        /// <summary>
        /// Gets the footer text. Any text associated with the footer, there must be at least one text message
        /// </summary>
        public IList<ITextTypeWrapper> FooterText
        {
            get
            {
                return this._footerText;
            }
        }

        /// <summary>
        /// Gets the severity. Optional - describes severity of problem
        /// </summary>
        public Severity Severity
        {
            get
            {
                return this._severity;
            }
        }
    }
}