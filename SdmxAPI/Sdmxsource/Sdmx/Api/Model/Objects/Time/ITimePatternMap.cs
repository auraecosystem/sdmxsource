// -----------------------------------------------------------------------
// <copyright file="ITimePatternMapObject.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-24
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Time
{
    /// <summary>
    /// Describes a mapping relationship between two Dataflows or data structures (DSDs). 
    /// Ultimately, the mapping rules are defined for the DSD, even if the structure map is in the context of a Dataflow.
    /// </summary>
    public interface ITimePatternMapObject : ITimeComponentMapObject
    {
        /// <summary>
        /// Gets the pattern to match.
        /// </summary>
        string Pattern { get; }

        /// <summary>
        /// Gets the pattern locale. Default is "en".
        /// </summary>
        string Locale { get; }
    }

}
