// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAnnotationSuperObject.cs" company="EUROSTAT">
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
//   An Annotation is a piece of information that can be held against an Annotable Object.
//   <p/>
//   It can be thought of as a placeholder for any extraneous information that needs to be stored,
//   when there is no other appropriate place to store the information.
//   @author Matt Nelson
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.Serialization;

    #endregion

    /// <summary>
    /// An Annotation is a piece of information that can be held against an Annotable Object.
    /// <p/>
    /// It can be thought of as a placeholder for any extraneous information that needs to be stored,
    /// when there is no other appropriate place to store the information.
    /// </summary>
    public interface IAnnotationSuperObject : ISerializable
    {
        #region Public Properties

        /// <summary>
        /// Return the text of the annotation in the default locale.
        /// </summary>
        string Text { get; }

        /// <summary>
        /// Return an IDictionary of all the available texts for this annotation.
        /// </summary>
        IDictionary<CultureInfo, string> Texts { get; }

        /// <summary>
        /// Return the title of the annotation
        /// </summary>
        string Title { get; }

        /// <summary>
        /// Return the type of the annotation.
        /// </summary>
        string Type { get; }

        /// <summary>
        /// Return the URI of the annotation.
        /// </summary>
        Uri Uri { get; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Return the text of the annotation in the given locale.
        /// </summary>
        /// <param name="locale">
        /// Locale to obtain the text for.
        /// </param>
        /// <returns>
        /// The text of the annotation in the given locale.
        /// </returns>
        string GetText(CultureInfo locale);

        #endregion
    }
}
