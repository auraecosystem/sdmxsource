// -----------------------------------------------------------------------
// <copyright file="IAnnotationURL.cs" company="EUROSTAT">
//   Date Created : 2022-01-04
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

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;

    /// <summary>
    /// IAnnotationUrlMutableObject defines an external resource. These can indicate localisation by specifying a language for the resource.
    /// Introduced in SDMX 3.0
    /// </summary>
    public interface IAnnotationUrlMutableObject : IMutableObject
    {
        /// <summary>
        /// Indicates the language of the resources at the URL, if it is localised. If this does not exist, the resource is not localised
        /// </summary>
        /// <returns>The language code; else <c>null</c></returns>
        string Locale { get; set; }

        /// <summary>
        /// The URL to the external resource
        /// </summary>
        string Uri { get; set; }
    }
}
