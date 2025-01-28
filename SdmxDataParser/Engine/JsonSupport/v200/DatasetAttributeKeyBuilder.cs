// -----------------------------------------------------------------------
// <copyright file="DatasetAttributeKeyBuilder.cs" company="EUROSTAT">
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
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class DatasetAttributeKeyBuilder : IKeyBuilder
{
    
    private readonly SpecificDataSetStateIndex _specificDataSetStateIndex;
    private readonly DatasetStructureIndex _datasetStructureIndex;
    private readonly Dictionary<string, IKeyValue> _componentsValues = new Dictionary<string, IKeyValue>(StringComparer.Ordinal);
    private IAnnotation[] _annotations;
    private IDataStructureObject _datastructure;
    private IDataflowObject _dataflow;

    public DatasetAttributeKeyBuilder(SpecificDataSetStateIndex specificDataSetStateIndex, DatasetStructureIndex datasetStructureIndex)
    {
        _specificDataSetStateIndex = specificDataSetStateIndex;
        _datasetStructureIndex = datasetStructureIndex;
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
        
        
        JsonKeyEntry jsonKeyEntry = new JsonKeyEntry();
        IMaintainableObject maintainableObject = _dataflow == null ? _datastructure : _dataflow;
        jsonKeyEntry.Index = _datasetStructureIndex.GetOrAddStructurePosition(maintainableObject);
        jsonKeyEntry.Attributes = attributeArray;
        if (_annotations != null)
        {
            jsonKeyEntry.Annotations = _annotations.Select(annotation => _specificDataSetStateIndex.GetAnnotationIndex(annotation)).ToArray();
        }
        
        return jsonKeyEntry;
    }
    
    private ComponentValue[] BuildAttributeArray()
    {
        var attributes = _specificDataSetStateIndex.DatasetAttributes;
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

}