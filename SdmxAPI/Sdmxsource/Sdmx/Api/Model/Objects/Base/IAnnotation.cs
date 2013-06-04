// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAnnotation.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Contains annotation information
//   <p />
//   Provides for non-documentation notes and annotations to be embedded in data and structure messages.
//   It provides optional fields for providing a title, a type description, a URI, and the text of the annotation.
//   <p />
//   This is an immutable Object - this Object can not be modified
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        #region Public Properties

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
        ///     Gets the URI - typically a Uri - which points to an external resource which may contain or supplement the annotation.
        ///     <p />
        ///     If a specific behaviour is desired, an annotation type should be defined which specifies the use of this field more exactly.
        /// </summary>
        /// <value> </value>
        Uri Uri { get; }

        #endregion
    }
}