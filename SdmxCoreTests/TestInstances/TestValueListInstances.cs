// -----------------------------------------------------------------------
// <copyright file="TestValueListInstances.cs" company="EUROSTAT">
//   Date Created : 2024-11-04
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

using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{
    public class TestValueListInstances
    {

        /// <summary>   
        /// </summary>
        /// <returns>
        ///  $, £, %, with text labels   
        /// </returns> 
        public static IValueListObject GetSymbols(string agencyId, string id, string version)
        {
            return TestValueListUtil.GenerateValuelist(agencyId, id, version,
                    "£ Pound",
                    "$ Dollar",
                    "% Percent",
                    "& Ampersand");
        }

        /// <summary>   
        /// </summary>
        /// <returns>
        /// $, %, with text labels 
        /// </returns> 
        public static IValueListObject GetSymbols2(string agencyId, string id, string version)
        {
            return TestValueListUtil.GenerateValuelist(agencyId, id, version,
                    "$ Dollar",
                    "% Percent");
        }

        /// <summary>   
        /// </summary>
        /// <returns>
        /// $, £, %, with text labels   
        /// </returns> 
        public static IValueListObject GetSymbols()
        {
            return GetSymbols("ACY", "VL_SYMBOLS", "1.0.0");
        }
    }

}