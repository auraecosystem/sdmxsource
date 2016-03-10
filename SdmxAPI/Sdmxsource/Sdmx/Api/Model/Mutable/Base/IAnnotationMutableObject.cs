// -----------------------------------------------------------------------
// <copyright file="IAnnotationMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The AnnotationMutableObject interface.
    /// </summary>
    public interface IAnnotationMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string Id { get; set; }

        /// <summary>
        ///     Gets the text.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Text { get; }

        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        ///     Gets or sets the type.
        /// </summary>
        string Type { get; set; }

        /// <summary>
        ///     Gets or sets the url.
        /// </summary>
        Uri Uri { get; set; }

        /// <summary>
        ///     The add text.
        /// </summary>
        /// <param name="text">
        ///     The text.
        /// </param>
        void AddText(ITextTypeWrapperMutableObject text);

        /// <summary>
        ///     The add text.
        /// </summary>
        /// <param name="locale">
        ///     The locale.
        /// </param>
        /// <param name="text">
        ///     The text.
        /// </param>
        void AddText(string locale, string text);
    }
}