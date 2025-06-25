// -----------------------------------------------------------------------
// <copyright file="SortOrder.cs" company="EUROSTAT">
//   Date Created : 2025-06-19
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
using System;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Exception;

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    public enum SortOrder
    {
        Asceding,
        Desceding
    }

    /// <summary>
    /// Extension methods for the SortOrder enumeration that provide string conversion functionality.
    /// </summary>
    /// <remarks>
    /// This class contains methods to convert between SortOrder enum values and their string representations,
    /// which is particularly useful for parsing user input and generating output in API responses.
    /// </remarks>
    public static class SortOrderExtensions
    {
        public static string ToString(this SortOrder sortOrder)
        {
            switch (sortOrder)
            {
                case SortOrder.Asceding:
                    return "asc";
                case SortOrder.Desceding:
                    return "desc";
                default:
                    throw new ArgumentOutOfRangeException(nameof(sortOrder));
            }
        }

        /// <summary>
        /// Converts a string representation of sort order to its corresponding SortOrder enum value.
        /// </summary>
        /// <param name="value">The string representation of sort order (e.g., "asc" or "desc")</param>
        /// <returns>The corresponding SortOrder enum value</returns>
        /// <exception cref="SdmxSemmanticException">Thrown when the provided string value doesn't match any valid sort order</exception>
        public static SortOrder GetSortOrder(string value)
        {
            foreach (SortOrder currentValue in Enum.GetValues(typeof(SortOrder)))
            {
                if (ToString(currentValue).Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return currentValue;
                }
            }

            StringBuilder sb = new StringBuilder();
            string concat = "";

            foreach (SortOrder sortOrder in Enum.GetValues(typeof(SortOrder)))
            {
                sb.Append(concat).Append(ToString(sortOrder));
                concat = ", ";
            }

            throw new SdmxSemmanticException($"Unknown Parameter {value} allowed parameters: {sb}");
        }
    }
  
}
