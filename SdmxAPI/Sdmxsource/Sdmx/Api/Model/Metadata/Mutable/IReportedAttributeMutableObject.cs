// -----------------------------------------------------------------------
// <copyright file="IReportedAttributeMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata.Mutable
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReportedAttributeMutableObject interface.
    /// </summary>
    public interface IReportedAttributeMutableObject : IIdentifiableMutableObject
    {
        /// <summary>
        ///     Gets the reported attributes.
        /// </summary>
        /// <value> child attributes </value>
        IList<IReportedAttributeObject> ReportedAttributes { get; }

        /// <summary>
        ///     Gets the structured Text is XHTML
        /// </summary>
        /// <value> the structured text in the default locale </value>
        string StructuredText { get; }

        /// <summary>
        ///     Gets the structured Text is XHTML
        /// </summary>
        /// <value> a list of structured texts for this component - will return an empty list if no Texts exist. </value>
        IList<ITextTypeWrapper> StructuredTexts { get; }

        /// <summary>
        ///     Gets the text.
        /// </summary>
        /// <value> the text in the default locale </value>
        string Text { get; }

        /// <summary>
        ///     Gets the texts.
        /// </summary>
        /// <value> a list of texts for this component - will return an empty list if no Texts exist. </value>
        IList<ITextTypeWrapper> Texts { get; }

        // /**
        // void setTexts(List<ITextTypeWrapper> texts);
        // */
        // * @return a list of texts for this component - will return an empty list if no Texts exist.

        // /**
        // * @return the text in the default locale
        // */
        // string getText();
        // /**
        // * Structured Text is XHTML
        // * @return a list of structured texts for this component - will return an empty list if no Texts exist.
        // */
        // List<ITextTypeWrapper> getStructuredTexts();
        // /**
        // * Structured Text is XHTML
        // * @return the structured text in the default locale
        // */
        // string getStructuredText();
        // /**
        // * @return child attributes
        // */
        // List<IReportedAttributeObject> getReportedAttributes();
    }
}