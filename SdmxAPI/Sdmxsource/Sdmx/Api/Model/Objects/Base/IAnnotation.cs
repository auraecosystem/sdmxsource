// -----------------------------------------------------------------------
// <copyright file="IAnnotation.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contains annotation information
    ///     <p />
    ///     Provides for non-documentation notes and annotations to be embedded in data and structure messages.
    ///     It provides optional fields for providing a title, a type description, a URI, and the text of the annotation.
    ///     <p />
    ///     This is an immutable Object - this Object can not be modified
    /// </summary>
    public interface IAnnotation : ISdmxObject
    {
        /// <summary>
        ///     Gets the title of the annotation, this is a free text field
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets a language-specific string which holds the text of the annotation
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modify the returned list will not
        ///     be reflected in the AnnotableObject instance
        /// </summary>
        /// <value> </value>
        IList<ITextTypeWrapper> Text { get; }

        /// <summary>
        ///     Gets the title of the annotation, this is a free text field
        /// </summary>
        /// <value> </value>
        string Title { get; }

        /// <summary>
        ///     Gets the type of annotation, this is a free text field
        ///     <p />
        ///     Is used to distinguish between annotations designed to support various uses.
        ///     The types are not enumerated, as these can be specified by the user or creator of the annotations.
        ///     The definitions and use of annotation types should be documented by their creator
        /// </summary>
        /// <value> </value>
        string Type { get; }

        /// <summary>
        ///     Gets the URI - typically a Uri - which points to an external resource which may contain or supplement the
        ///     annotation.
        ///     If a specific behavior is desired, an annotation type should be defined which specifies the use of this field more
        ///     exactly.
        /// </summary>
        /// <value> </value>
        Uri Uri { get; }
    }
}