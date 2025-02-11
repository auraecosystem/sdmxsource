// -----------------------------------------------------------------------
// <copyright file="ComponentValue.cs" company="EUROSTAT">
//   Date Created : 2025-01-21
//   Copyright (c) 2012, 2025 by the European Union.
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
// 
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class ComponentValue
{
    public List<List<ITextTypeWrapper>> MultiLingualValueArray { get; }
    public string ScalarValue { get; }

    public static ComponentValue Null { get; } = new ComponentValue();
    public enum ValueType
    {
        Null = 0,
        Position = 1,
        Array = 2,
        MultiLingualText = 3,
        ScalarValue = 4,
        MultiLingualTextArray = 5
    }
    
    public ValueType ComponentValueType { get; private set; }
    
    /// <summary>
    /// Index to a value to structure
    /// </summary>
    public int Position {get; private set;}
    
    public string[] ArrayValues {get; private set;}
    
    public List<ITextTypeWrapper> MultiLingualValue {get; private set;}

    public ComponentValue()
    {
        ComponentValueType = ValueType.Null;
    }

    public ComponentValue(int position)
    {
        Position = position;
        ComponentValueType = ValueType.Position;
    }

    public ComponentValue(IEnumerable<string> arrayValues, TextEnumType textEnumType = TextEnumType.Null)
    {
        ComponentValueType = ValueType.Array;
        ScalarType = textEnumType;
        ArrayValues = arrayValues.ToArray();
    }
    public ComponentValue(List<ITextTypeWrapper> multiLingualValue)
    {
        ComponentValueType = ValueType.MultiLingualText;
        MultiLingualValue = multiLingualValue;
    }

    public ComponentValue(string scalarValue, TextEnumType textEnumType = TextEnumType.Null)
    {
        ScalarValue = scalarValue;
        ScalarType = textEnumType;
        ComponentValueType = ValueType.ScalarValue;
    }

    public TextEnumType ScalarType { get; set; }

    public ComponentValue(List<List<ITextTypeWrapper>> multiLingualValueArray)
    {
        ComponentValueType = ValueType.MultiLingualTextArray;
        MultiLingualValueArray = multiLingualValueArray;
    }
}