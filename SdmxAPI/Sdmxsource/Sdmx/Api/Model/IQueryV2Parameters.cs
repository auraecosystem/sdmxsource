// -----------------------------------------------------------------------
// <copyright file="IQueryV2Parameters.cs" company="EUROSTAT">
//   Date Created : 2025-06-29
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
using Org.Sdmxsource.Sdmx.Api.Model.Query;

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    public interface IQueryV2Parameters 
    {
        int? Limit { get; }
        int? OffSet { get; }

        /// <summary>
        ///  The order in which the returned data should be sorted
        /// </summary>
        /// <returns>
        ///  sort parameter as <see cref="SortFilter"/>
        /// </returns> 
        IList<SortFilter> SortFilters { get; }
    }
}
