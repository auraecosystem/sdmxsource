// -----------------------------------------------------------------------
// <copyright file="IAnnotation.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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

        /// <summary>
        ///     AnnotationURL is a URI - typically a URL - which points to an external resource which may contain or supplement
	    ///     the annotation.These can be localised by indicating a language for the resource. If a language is not specified,
        ///     the resource is assumed to not be localised. If a specific behavior is desired, an annotation type should be
        ///     defined which specifies the use of this field more exactly.
        ///     Introduced in SDMX 3.0.0
        /// </summary>
        /// <returns>
        ///     The immutable list of AnnotationURL; else an empty list
        /// </returns>
        // TODO uncomment and implement
        //IList<IAnnotationURL> Url();

        /// <summary>
        /// AnnotationValue holds a non-localised value for the annotation
	    /// Introduced in SDMX 3.0.0
        /// </summary>
        // TODO uncomment and implement
        //string Value { get; }
    }
}