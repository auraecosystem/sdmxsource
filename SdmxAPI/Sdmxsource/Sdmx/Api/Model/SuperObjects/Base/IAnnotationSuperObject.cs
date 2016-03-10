// -----------------------------------------------------------------------
// <copyright file="IAnnotationSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;

    #endregion

    /// <summary>
    ///     An Annotation is a piece of information that can be held against an Annotable Object.
    ///     <p />
    ///     It can be thought of as a placeholder for any extraneous information that needs to be stored, where there is no
    ///     other appropriate place to store this.
    /// </summary>
    public interface IAnnotationSuperObject
    {
        /// <summary>
        ///     Gets the text of the annotation in the default locale
        /// </summary>
        /// <value> </value>
        string Text { get; }

        /// <summary>
        ///     Gets the text of the annotation in the default locale
        /// </summary>
        /// <value> </value>
        IDictionary<CultureInfo, string> Texts { get; }

        /// <summary>
        ///     Gets the title of the annotation
        /// </summary>
        /// <value> </value>
        string Title { get; }

        /// <summary>
        ///     Gets the type of the annotation
        /// </summary>
        /// <value> </value>
        string Type { get; }

        /// <summary>
        ///     Gets the Uri of the annotation
        /// </summary>
        /// <value> </value>
        Uri Url { get; }

        /// <summary>
        ///     Gets the text of the annotation in the given locale
        /// </summary>
        /// <param name="locale">
        ///     The locale
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string GetText(CultureInfo locale);
    }
}