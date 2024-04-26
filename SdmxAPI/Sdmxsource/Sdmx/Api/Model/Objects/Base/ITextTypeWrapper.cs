// -----------------------------------------------------------------------
// <copyright file="ITextTypeWrapper.cs" company="EUROSTAT">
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
    /// <summary>
    ///     Contains a locale alongside the string value, the value may be in HTML
    /// </summary>
    public interface ITextTypeWrapper : ISdmxObject
    {
        /// <summary>
        ///     Gets a value indicating whether the HTML is text.
        /// </summary>
        /// <value> </value>
        bool Html { get; }

        /// <summary>
        ///     Gets the locale of the text string, retrievable by getValue()
        /// </summary>
        /// <value> </value>
        string Locale { get; }

        /// <summary>
        ///     Gets the text, in the locale given by getLocale()
        /// </summary>
        /// <value> </value>
        string Value { get; }

        /// <summary>
        /// Documented from the java.util.Locale
        /// Returns the language code of this Locale. 
        /// Note: ISO 639 is not a stable standard— some languages' codes have changed. Locale's constructor recognizes both the new and the old codes for the languages whose codes have changed, but this function always returns the old code. If you want to check for a specific language whose code has changed, don't do 
        /// 
        /// To fix this, the comparison between a Local language should be done on this method, not the getLocaleMethod
        /// if (locale.getLanguage().equals(textType.getLocale())) // BAD!
        ///    
        /// Instead, do 
        ///  if (locale.getLanguage().equals(textType.getISO639Language()))
        /// </summary>
        string ISO639Language { get; }
    }
}