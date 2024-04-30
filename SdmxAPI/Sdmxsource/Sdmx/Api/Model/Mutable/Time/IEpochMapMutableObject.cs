// -----------------------------------------------------------------------
// <copyright file="IEpochMapMutableObject.cs" company="EUROSTAT">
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
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time
{
    /// <summary>
    /// A specialization of <see cref="ITimeComponentMapMutableObject"/> used to describe a numerical representation of time, and how this maps to SDMX Time Periods.
    /// </summary>
    public interface IEpochMapMutableObject : ITimeComponentMapMutableObject
    {
        /// <summary>
        /// Gets or sets the start period where the first interval starts.
        /// </summary>
        /// <remarks>
        /// Returns a non-null property, the start period where the first interval starts.
        /// For example, UNIX Time would return 1970.
        /// </remarks>
        /// <returns>The start period</returns>
        string BasePeriod { get; set; }

        /// <summary>
        /// Gets or sets the duration of each interval.
        /// </summary>
        /// <remarks>
        /// Returns a non-null property, the duration of each interval.
        /// For example, UNIX time would return MILLISECONDS.
        /// </remarks>
        /// <returns>The epoch interval</returns>
        EPOCH EpochInterval { get; set; }
    }

}
