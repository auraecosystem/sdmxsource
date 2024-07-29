// -----------------------------------------------------------------------
// <copyright file="ICommonTimePeriodFilter.cs" company="EUROSTAT">
//   Date Created : 2024-07-03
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
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;

namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common
{
    /// <summary> 
    /// Holds a time range provided by the user. 
    /// {@code {c[TIME_PERIOD]=ge:2005-01+lt:2005-03,ge:2006-01+le:2006-03}} will be translated in 
    /// two instances of this class 
    /// One with startOrEqualPeriod = 2005-01 ( Inclusive) , endPeriod = 2005-03 (Exclusive) 
    /// Another with startOrEqualPeriod = 2006-01 ( Inclusive) , endPeriod = 2006-03 (Inclusive) 
    /// 
    /// </summary> 
    public interface ICommonTimePeriodFilter
    {

        /// <summary> 
        /// Gets the Logical operator 
        /// </summary>
        /// <returns>
        /// one of {@code AND}, {@code OR} or {@code NONE} for root values 
        /// </returns> 
        LogicalOperator LogicalOperator { get; }

        /// <summary> 
        /// Gets the end period, if set 
        /// </summary>
        /// <returns>
        /// The {@link SdmxDate} or null 
        /// </returns> 
        ISdmxDate EndPeriod { get; }

        /// <summary> 
        /// Get the Start or Equal period value, if set 
        /// </summary>
        /// <returns>
        /// The {@link SdmxDate} or null 
        /// </returns> 
        ISdmxDate StartOrEqualPeriod { get; }

        /// <summary> 
        /// Create a new {@link CommonTimePeriodFilter} with new {@link #LogicalOperator} 
        /// </summary>
        /// <param name=" logicalOperator"> The logical (AND,OR) operator to use 
        /// </param>
        /// <returns>
        /// A new instance with the given logical operator 
        /// </returns> 
        ICommonTimePeriodFilter With(LogicalOperator logicalOperator);
    }

}