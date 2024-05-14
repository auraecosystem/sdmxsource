// -----------------------------------------------------------------------
// <copyright file="MappedValueMutableCore.cs" company="EUROSTAT">
//   Date Created : 2024-05-09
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
        private string _value;
        private bool _isRegEx;
        private int _startIndex = 0;
        private int _endIndex = 0;

        public MappedValueMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
        }

        public MappedValueMutableCore(IMappedValueObject createdFrom)
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
            this._value = createdFrom.Value;
            this._isRegEx = createdFrom.IsRegEx;
            this._startIndex = createdFrom.StartIndex;
            this._endIndex = createdFrom.EndIndex;
        }

        public string Value 
        {
            get => _value;
            set => _value = value;
        }
            
        public bool RegEx
        {
            get => _isRegEx;
            set => _isRegEx = value;
        }     

        public int StartIndex
        {
            get => _startIndex;
            set => _startIndex = value;
        } 
             
        public int EndIndex
        {
            get => _endIndex; 
            set => _endIndex = value;
        }
            
    }

}