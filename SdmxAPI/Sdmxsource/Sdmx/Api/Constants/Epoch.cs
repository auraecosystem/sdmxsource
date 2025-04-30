// -----------------------------------------------------------------------
// <copyright file="Epocg.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-23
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

using System;
using System.Linq;

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    public enum EPOCH
    {
        day,
        second,
        millisecond,
        microsecond,
        nanosecond,
        
    }

    public static class EpochExtensions
    {
        /// <summary>
        ///   Gets the EPOCH enum value from string
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static EPOCH FromString(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException(text);
            }

            if (Enum.TryParse(text, true, out EPOCH result))
            {
                return result;
            }

            throw new ArgumentException($"'{text}' is not a valid EPOCH value.");
        }
    }
}
