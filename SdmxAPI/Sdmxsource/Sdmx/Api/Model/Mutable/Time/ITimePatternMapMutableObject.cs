// -----------------------------------------------------------------------
// <copyright file="ITimePatternMapMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time
{
    /// <summary>
    /// A specialization of <see cref="ITimeComponentMapMutableObject"/> used to describe a string representation of time, and how this maps to SDMX Time Periods.
    /// </summary>
    public interface ITimePatternMapMutableObject : ITimeComponentMapMutableObject
    {
        /// <summary>
        /// Gets or sets the immutable map of patterns to output frequency Id, or pattern to null if the output frequency is obtained from the output frequency in the <see cref="ITimeComponentMapMutableBean"/>.
        /// </summary>
        /// <returns>The pattern</returns>
        string Pattern { get; set; }

        /// <summary>
        /// Gets or sets the locale.
        /// </summary>
        /// <returns>The locale</returns>
        string Locale { get; set; }
    }

}
