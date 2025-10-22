// -----------------------------------------------------------------------
// <copyright file="BuilderUtils.cs" company="EUROSTAT">
//   Date Created : 2025-01-22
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
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal static class BuilderUtils
{
    
    private static readonly HashSet<TextEnumType> _nonStringTypes = new HashSet<TextEnumType>(new []
            {
                TextEnumType.BigInteger,
                TextEnumType.Count,
                TextEnumType.Decimal,
                TextEnumType.Double,
                TextEnumType.ExclusiveValueRange,
                TextEnumType.Float,
                TextEnumType.InclusiveValueRange,
                TextEnumType.Incremental,
                TextEnumType.Integer,
                TextEnumType.Long,
                TextEnumType.Short
            });

    public static bool IsStringType(TextEnumType textEnumType = TextEnumType.String)
    {
        return _nonStringTypes.Contains(textEnumType);
    }
    public static ComponentValue BuildComponentValue(SpecificDataSetStateIndex specificDataSetStateIndex, Dictionary<string, IKeyValue> componentsValues, IComponent attribute, bool isMetadataAttribute = false)
    {
        string attributeId = !isMetadataAttribute ? attribute.Id : attribute.GetFullIdPath(false);
        ComponentValue componentValue = ComponentValue.Null;
        if (!componentsValues.TryGetValue(attributeId, out var keyValue))
        {
            return componentValue;
        }

        if (!specificDataSetStateIndex.IsComplex(attribute))
        {
            if (keyValue.Code != null)
            {
                return new ComponentValue(specificDataSetStateIndex.GetReportedIndex(keyValue.Concept, keyValue.Code));
            }
        }
        else if (ObjectUtil.ValidCollection<IComplexNodeValue>(keyValue.ComplexNodeValues))
        {
            if (DataStructureUtil.IsArray(attribute))
            {
                if (attribute.IsMultilingual)
                {
                    var textTypeWrappers = keyValue.ComplexNodeValues.Select(value => value.TextValues).ToList();
                    // not supported yet
                    return new ComponentValue(textTypeWrappers);
                }

                return new ComponentValue(keyValue.ComplexNodeValues.Select(value => value.Code));
            }

            if (attribute.IsMultilingual)
            {
                var textTypeWrappers = keyValue.ComplexNodeValues.Select(value => value.TextValues).FirstOrDefault();
                if (textTypeWrappers != null)
                {
                    return new ComponentValue(textTypeWrappers);
                }
            }
        }
        else
        {
            return new ComponentValue(keyValue.Code);
        }

        return componentValue;
    }
    
    public static ComponentValue BuildMeasureValue(SpecificDataSetStateIndex specificDataSetStateIndex, Dictionary<string, IKeyValue> componentsValues, IMeasure measure)
    {
        bool isStringType = measure.TextType == null || !_nonStringTypes.Contains(measure.TextType.EnumType); 
        string attributeId = measure.Id;
        ComponentValue componentValue = isStringType ? new ComponentValue(string.Empty) : ComponentValue.Null;
        if (!componentsValues.TryGetValue(attributeId, out var keyValue))
        {
            return componentValue;
        }

        if (!specificDataSetStateIndex.IsComplex(measure))
        {
            return new ComponentValue(keyValue.Code, measure.TextType?.EnumType ?? TextEnumType.String);
        }
        else if (ObjectUtil.ValidCollection<IComplexNodeValue>(keyValue.ComplexNodeValues))
        {
            if (DataStructureUtil.IsArray(measure))
            {
                if (measure.IsMultilingual)
                {
                    var textTypeWrappers = keyValue.ComplexNodeValues.Select(value => value.TextValues).ToList();
                    // not supported yet
                    return new ComponentValue(textTypeWrappers);
                }

                return new ComponentValue(keyValue.ComplexNodeValues.Select(value => value.Code), measure.TextType?.EnumType ?? TextEnumType.String);
            }

            if (measure.IsMultilingual)
            {
                var textTypeWrappers = keyValue.ComplexNodeValues.Select(value => value.TextValues).FirstOrDefault();
                if (textTypeWrappers != null)
                {
                    return new ComponentValue(textTypeWrappers);
                }
            }
        }

        return componentValue;
    }
}