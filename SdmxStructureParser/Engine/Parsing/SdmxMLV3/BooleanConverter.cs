// -----------------------------------------------------------------------
// <copyright file="BooleanConverter.cs" company="EUROSTAT">
//   Date Created : 2022-01-18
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

namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Parsing.SdmxMLV3
{
    using System;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// A class that relates the Sdmx ML v3.0 boolean value to <see cref="bool"/>.
    /// </summary>
    public class BooleanConverter
    {
        /// <summary>
        /// Convert an Sdmx ML v3.0 boolean value to nullable <see cref="bool"/>
        /// </summary>
        /// <param name="xmlBoolean">The xml boolean value to convert.</param>
        /// <returns><c>true</c> or <c>false</c> if the convertion succeeds, <c>null</c> otherwise.</returns>
        public static bool? ToBoolean(string xmlBoolean)
        {
            if (string.IsNullOrEmpty(xmlBoolean))
            {
                throw new ArgumentNullException(nameof(xmlBoolean));
            }
            switch (xmlBoolean.Trim())
            {
                case "1":
                case "true":
                    return true;
                case "0":
                case "false":
                    return false;
            }

            return null;
        }

        /// <summary>
        /// Validates an xml value for boolean.
        /// </summary>
        /// <param name="xmlBoolean">The xml value to validate.</param>
        /// <returns><c>true</c> if value is boolean.</returns>
        public static bool IsBoolean(string xmlBoolean)
        {
            if (!ObjectUtil.ValidString(xmlBoolean))
            {
                return false;
            }
            switch (xmlBoolean.Trim())
            {
                case "1":
                case "true":
                case "0":
                case "false":
                    return true;
                default:
                    return false;
            }
        }
    }
}