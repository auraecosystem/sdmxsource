// -----------------------------------------------------------------------
// <copyright file="RestSortFilterParserV2.cs" company="EUROSTAT">
//   Date Created : 2025-06-19
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Query;

namespace Org.Sdmxsource.Sdmx.SdmxBeans.Model.Beans.Reference
{
    public static class RestSortFilterParserV2
    {

        /// <summary>
        ///  Parses a string containing sort filter expressions into a list of SortFilter objects.
        /// </summary>
        /// <param name="value">A string containing one or more sort filter expressions separated by '+' or space characters.
        ///  Each expression can be in the form of "componentId" or "componentId:sortOrder" where sortOrder is "asc" or "desc".</param>
        /// <returns>A list of SortFilter objects representing the parsed sort expressions. 
        ///  Returns an empty list if the input string is null, empty, or contains only whitespace.</returns>
        /// <remarks>
        /// Examples of valid input:
        /// - "TIME_PERIOD" (defaults to ascending order)
        /// - "TIME_PERIOD:desc" (explicitly sets descending order)
        /// - "TIME_PERIOD:asc+REF_AREA:desc" (multiple sort filters separated by '+')
        /// - "TIME_PERIOD REF_AREA:desc" (multiple sort filters separated by space)
        /// </remarks>
        public static List<SortFilter> Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<SortFilter>();
            }

            var sortFilterList = new List<SortFilter>();

            string[] sortFilters = value.Split(new char[] { '+', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string sort in sortFilters.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                string[] sortParts = sort.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);

                if (sortParts.Length == 1)
                {
                    sortFilterList.Add(new SortFilter(sortParts[0].Trim()));
                }
                else if (sortParts.Length >= 2)
                {
                    sortFilterList.Add(new SortFilter(sortParts[0].Trim(),
                        SortOrderExtensions.GetSortOrder(sortParts[1].Trim())));
                }
            }

            return sortFilterList;
        }
    }
}
