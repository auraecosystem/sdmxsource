// -----------------------------------------------------------------------
// <copyright file="MappedValueMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-05-09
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///  Defines the rule for a mapping from a single source value for example
    ///  to map a value GBP, the value should simply be GBP.  However complex rules such as value must
    ///  start with GBP can be applied using value as GBP and an end index of 2 (0 indexed) which is interpreted as
    ///  the first three letters should be GBP.  The value may also be a regular expression used to pattern match.
    /// </summary> 
    public class MappedValueMutableCore : MutableCore, IMappedValueMutableObject
    {
        private static readonly long serialVersionUID = 1l;
        private string value;
        private bool isRegEx;
        private int startIndex = 0;
        private int endIndex = 0;

        public MappedValueMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
        }

        public MappedValueMutableCore(IMappedValueObject createdFrom)
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
            this.value = createdFrom.Value;
            this.isRegEx = createdFrom.IsRegEx();
            this.startIndex = createdFrom.StartIndex;
            this.endIndex = createdFrom.EndIndex;
        }

        public string Value => value;
       
        public IMappedValueMutableObject SetValue(string value)
        {
            this.value = value;
            return this;
        }

        public bool IsRegEx()
        {
            return isRegEx;
        }

        public IMappedValueMutableObject SetRegEx(bool isRegEx)
        {
            this.isRegEx = isRegEx;
            return this;
        }

        public int StartIndex => startIndex;
        
        public IMappedValueMutableObject SetStartIndex(int startIndex)
        {
            this.startIndex = startIndex;
            return this;
        }

        public int EndIndex => endIndex;
       
        public IMappedValueMutableObject SetEndIndex(int endIndex)
        {
            this.endIndex = endIndex;
            return this;
        }
    }

}