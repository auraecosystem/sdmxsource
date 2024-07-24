// -----------------------------------------------------------------------
// <copyright file="ValidityType.cs" company="EUROSTAT">
//   Date Created : 2024-07-19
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

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    public sealed class ValidityType
    {
        public static readonly ValidityType STANDARD = new ValidityType("standard");
        public static readonly ValidityType ITEM_VALIDITY = new ValidityType("item");
        public static readonly ValidityType TEMPLATE = new ValidityType("template");
        public static readonly ValidityType GENERATED = new ValidityType("generated");

        private readonly string _text;

        private ValidityType(string text)
        {
            this._text = text;
        }

        public static ValidityType GetValidityType(string validityType)
        {
            foreach (ValidityType type in new[] { STANDARD, ITEM_VALIDITY, TEMPLATE, GENERATED })
            {
                if (type._text.Equals(validityType))
                {
                    return type;
                }
            }
            throw new ArgumentException(validityType + " is not a valid value");
        }

        public override string ToString()
        {
            return _text;
        }
    }
}
