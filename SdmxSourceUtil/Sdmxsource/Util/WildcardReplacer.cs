// -----------------------------------------------------------------------
// <copyright file="VersionableUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Query;

namespace Org.Sdmxsource.Util
{
    public static class WildcardHelper
    {
        public static string ReplaceWildcards(string value)
        {
            return value.Replace("+", string.Empty)
                        .Replace("~", string.Empty)
                        .Replace("*", string.Empty);
        }

        public static bool ContainsWildcards(string value)
        {
            return value.Contains("+") || value.Contains("~") || value.Contains("*");
        }

        public static bool ContainsPlus(string value)
        {
            return value.Contains("+");
        }

        public static bool ContainsTilde(string value)
        {
            return value.Contains("~");
        }

        public static bool ContainsAsterisk(string value)
        {
            return value.Contains("*");
        }

        internal static bool IsWildcard(string value)
        {
            return value == "+" || value == "~" || value == "*";
        }
    }

}