// -----------------------------------------------------------------------
// <copyright file="ITextTypeObject.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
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
using System.Collections.Generic;

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary> 
    /// A single text entry that can have representation in multiple languages 
    /// </summary> 
    public interface ITextTypeObject : ISdmxObject
    {

        /// <summary> 
        ///  The text for each language 
        /// </summary>
        IList<ITextTypeWrapper> Text { get; }

        /// <summary> 
        /// Returns the text in the current language as defined by ClientRequest.Locale - if this is null, 
        /// returns text for language 'en', if this is null then returns the first text entry in the list of TextTypeWrapper 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        string TextForCurrentLanguage { get; }

    }
}