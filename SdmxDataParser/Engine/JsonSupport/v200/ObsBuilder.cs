// -----------------------------------------------------------------------
// <copyright file="ObsBuilder.cs" company="EUROSTAT">
//   Date Created : 2025-01-24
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
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class ObsBuilder : IKeyBuilder
{
    
    private readonly SpecificDataSetStateIndex _specificDataSetStateIndex;
    private readonly Dictionary<string, IKeyValue> _componentsValues = new Dictionary<string, IKeyValue>(StringComparer.Ordinal);
    private IAnnotation[] _annotations;
    private IDataStructureObject _datastructure;
    private IDataflowObject _dataflow;

    public ObsBuilder(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _specificDataSetStateIndex = specificDataSetStateIndex;
    }

    public IKeyBuilder WithMeasureValue(IKeyValue measureValue)
    {
        _componentsValues.Add(measureValue.Concept, measureValue);
        return this;
    }

    public IKeyBuilder WithKeyValue(IKeyValue dimensionKeyValue)
    {
        _componentsValues.Add(dimensionKeyValue.Concept, dimensionKeyValue);
        return this;
    }

    public IKeyBuilder WithAttributeValue(IKeyValue attributeKeyValue)
    {
        _componentsValues.Add(attributeKeyValue.Concept, attributeKeyValue);
        return this;
    }

    public IKeyBuilder WithAnnotations(params IAnnotation[] annotations)
    {
        if (ObjectUtil.ValidArray(annotations))
        {
            this._annotations = annotations;
        }
                
        return this;
    }

    public IKeyBuilder WithDataflow(IDataflowObject dataflowObject)
    {
        this._dataflow = dataflowObject;
        return this;
    }

    public IKeyBuilder WithDataStructure(IDataStructureObject dataStructureObject)
    {
        _datastructure = dataStructureObject;
        return this;
    }

    public JsonKeyEntry Build()
    {
        var attributeArray = BuildAttributeArray();
        var measureArray = BuildMeasures();
        
        JsonKeyEntry jsonKeyEntry = new JsonKeyEntry();
        if (!_specificDataSetStateIndex.IsFlat)
        {
            var seriesKey = BuildSeriesKey();
            jsonKeyEntry.Key = string.Join(":", seriesKey);
        }
        jsonKeyEntry.Attributes = attributeArray;
        jsonKeyEntry.Annotations = _annotations?.Select(annotation => _specificDataSetStateIndex.GetAnnotationIndex(annotation)).ToArray();
        jsonKeyEntry.Measures = measureArray;
        return jsonKeyEntry;
    }
    
    private ComponentValue[] BuildAttributeArray()
    {
        var attributes = _specificDataSetStateIndex.ObservationAttributes;
        var length = attributes.Length;
        var attributeArray = new ComponentValue[length];
        for (var index = 0; index < attributes.Length; index++)
        {
            var attributeId = attributes[index];
            var attribute = _datastructure.GetAttribute(attributeId);
            var componentValue = BuilderUtils.BuildComponentValue(_specificDataSetStateIndex, _componentsValues, attribute);
    
            attributeArray[index] = componentValue;
        }
    
        return attributeArray;
    }
    private ComponentValue[] BuildMeasures()
    {
        var measures = _specificDataSetStateIndex.Measures;
        var length = measures.Length;
        var measureArray = new ComponentValue[length];
        for (var index = 0; index < measures.Length; index++)
        {
            var measureId = measures[index];
            var measure = _datastructure.GetMeasure(measureId);
            var componentValue = BuilderUtils.BuildMeasureValue(_specificDataSetStateIndex, _componentsValues, measure);
        
            measureArray[index] = componentValue;
        }
        
        return measureArray;
    }
    private string[] BuildSeriesKey()
    {
        var dimensions = _specificDataSetStateIndex.ObservationDimensions;
        var seriesKey = new string[dimensions.Length];
        for (var i = 0; i < dimensions.Length; i++)
        {
            var dimension = dimensions[i];
            if (_componentsValues.TryGetValue(dimension, out var keyValue))
            {
                if (SpecialDimensionValue.IsSpecialDimensionValue(keyValue.Code))
                {
                    seriesKey[i] = keyValue.Code;
                }
                else
                {
                    seriesKey[i] = _specificDataSetStateIndex.GetReportedIndex(keyValue.Concept, keyValue.Code).ToString(CultureInfo.InvariantCulture);
                }
            }
            else
            {
                // Maybe throw an error here ?
                seriesKey[i] = "";
            }
        }

        return seriesKey;
    }
}