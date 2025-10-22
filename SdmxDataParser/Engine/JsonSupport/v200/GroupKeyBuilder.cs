// -----------------------------------------------------------------------
// <copyright file="GroupKeyBuilder.cs" company="EUROSTAT">
//   Date Created : 2025-01-20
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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

/// <summary>
/// Build group
/// </summary>
internal class GroupKeyBuilder : IKeyBuilder
{
    private readonly SpecificDataSetStateIndex _specificDataSetStateIndex;
    private readonly Dictionary<string, IKeyValue> _componentsValues = new Dictionary<string, IKeyValue>(StringComparer.Ordinal);
    private readonly string _groupId;
    private IAnnotation[] _annotatotions;
    private IDataStructureObject _datastructure;
    private IDataflowObject _dataflow;

    private GroupKeyBuilder(SpecificDataSetStateIndex specificDataSetStateIndex, string groupId)
    {
        _groupId = groupId;
        _specificDataSetStateIndex = specificDataSetStateIndex;
    }
    
    public static GroupKeyBuilder NewBuilder(SpecificDataSetStateIndex specificDataSetStateIndex, string groupId)
    {
        return new GroupKeyBuilder(specificDataSetStateIndex, groupId);
    }

    public IKeyBuilder WithKeyValue(IKeyValue dimensionKeyValue)
    {
        if (dimensionKeyValue == null)
        {
            throw new ArgumentNullException(nameof(dimensionKeyValue));
        }
        this._componentsValues.Add(dimensionKeyValue.Concept, dimensionKeyValue);
        return this;
    }

    public IKeyBuilder WithAttributeValue(IKeyValue attributeKeyValue)
    {
        if (attributeKeyValue == null)
        {
            throw new ArgumentNullException(nameof(attributeKeyValue));
        }

        this._componentsValues.Add(attributeKeyValue.Concept, attributeKeyValue);
        return this;
    }

    public IKeyBuilder WithMeasureValue(IKeyValue measureValueKey)
    {
        throw new NotImplementedException();
    }

    public IKeyBuilder WithAnnotations(params IAnnotation[] annotations)
    {
        if (ObjectUtil.ValidArray(annotations))
        {
            this._annotatotions = annotations;
        }
        
        return this;
    }

    public IKeyBuilder WithDataflow(IDataflowObject dataflowObject)
    {
        _dataflow = dataflowObject;
        return this;
    }

    public IKeyBuilder WithDataStructure(IDataStructureObject dataStructureObject)
    {
        _datastructure = dataStructureObject;
        return this;
    }

    public JsonKeyEntry Build()
    {
        var groupKeyArr = BuildGroupKey();

        var attributeArray = BuildGroupAttributeArray();

        JsonKeyEntry jsonKeyEntry = new JsonKeyEntry();
        jsonKeyEntry.Key = string.Join(":", groupKeyArr);
        jsonKeyEntry.Attributes = attributeArray;
        jsonKeyEntry.Annotations = _annotatotions?.Select(annotation => _specificDataSetStateIndex.GetAnnotationIndex(annotation)).ToArray();
        return jsonKeyEntry;
    }

    private ComponentValue[] BuildGroupAttributeArray()
    {
        var dimensionGroupAttributes = _specificDataSetStateIndex.DimensionGroupAttributes;
        var length = dimensionGroupAttributes.Length;
        var attributeArray = new ComponentValue[length];
        foreach (var attributeId in dimensionGroupAttributes)
        {
            int? index = _specificDataSetStateIndex.GetAttributePosition(AttributeAttachmentLevel.Group, attributeId);
            if (!index.HasValue)
            {
                continue;
            }
            var attribute = _datastructure.GetAttribute(attributeId);
            ComponentValue componentValue = ComponentValue.Null;
            if (attribute == null) {

                // metadata attribute 
                IMetadataAttributeObject metadataAttributeObject = _specificDataSetStateIndex.CurrentMsdObject?.MetadataAttributes?.FirstOrDefault(m => string.Equals(m.GetFullIdPath(false), attributeId, StringComparison.Ordinal));
                if (metadataAttributeObject != null) 
                {
                    componentValue = BuilderUtils.BuildComponentValue(_specificDataSetStateIndex, _componentsValues, metadataAttributeObject, true);
                }
            }
            else 
            {

                componentValue = BuilderUtils.BuildComponentValue(_specificDataSetStateIndex, _componentsValues, attribute);
            }

            attributeArray[index.Value] = componentValue;
        }

        return attributeArray;
    }

    private string[] BuildGroupKey()
    {
        var dimensions = _datastructure.GetDimensions();
        var groupKeyArr = new string[dimensions.Count];
        foreach (var dimension in dimensions)
        {
            int index = _specificDataSetStateIndex.GetDimensionPosition(dimension.Id);
            if (_componentsValues.TryGetValue(dimension.Id, out var keyValue))
            {
                groupKeyArr[index] = SpecialDimensionValue.IsSpecialDimensionValue(keyValue.Code)
                    ? keyValue.Code
                    : _specificDataSetStateIndex.GetReportedIndex(keyValue.Concept, keyValue.Code).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                groupKeyArr[index] = "";
            }
        }

        return groupKeyArr;
    }
}