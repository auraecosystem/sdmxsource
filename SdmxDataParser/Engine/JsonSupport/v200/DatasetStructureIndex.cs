// -----------------------------------------------------------------------
// <copyright file="DatasetStructureIndex.cs" company="EUROSTAT">
//   Date Created : 2025-01-26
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
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class DatasetStructureIndex
{
    private readonly ISdmxSuperObjectRetrievalManager _superObjectRetrievalManager;
    private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;

    private readonly Dictionary<IMaintainableObject, List<int>> _structureDatasets = new Dictionary<IMaintainableObject, List<int>>();
    private readonly Dictionary<IMaintainableObject, SpecificDataSetStateIndex> _structureComponentValueIndex = new Dictionary<IMaintainableObject, SpecificDataSetStateIndex>();
    private readonly Dictionary<IMaintainableObject, int> _structurePosition = new Dictionary<IMaintainableObject, int>();

    public int CurrentDataSetIndex { get; private set; }

    public Dictionary<IMaintainableObject, SpecificDataSetStateIndex> StructureComponentValueIndices => _structureComponentValueIndex;


    public DatasetStructureIndex(ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ISdmxObjectRetrievalManager objectRetrievalManager)
    {
        _superObjectRetrievalManager = superObjectRetrievalManager;
        _objectRetrievalManager = objectRetrievalManager;
        CurrentDataSetIndex = -1;
    }

    public IList<int> GetDatasetsForStructure(IMaintainableObject dataStructureObject)
    {
        return _structureDatasets.TryGetValue(dataStructureObject, out var list) ? list : [];
    }

    public SpecificDataSetStateIndex StartNewDataset(IDataflowObject dataflowObject, IDataStructureObject dataStructureObject, string dimensionAtObservation, bool isFlat)
    {
        IMaintainableObject maintainableObject = dataflowObject == null ?  dataStructureObject : dataflowObject;
        CurrentDataSetIndex++;
        StoreDatasetsForStructure(maintainableObject, CurrentDataSetIndex);
        if (_structureComponentValueIndex.TryGetValue(maintainableObject, out var componentIndex))
        {
            return componentIndex;
        }
        componentIndex = new SpecificDataSetStateIndex(dataflowObject, dataStructureObject, _objectRetrievalManager, dimensionAtObservation, isFlat, _superObjectRetrievalManager, false);
        _structureComponentValueIndex.Add(maintainableObject, componentIndex);
        return componentIndex;
    }

    private void StoreDatasetsForStructure(IMaintainableObject dataStructureObject, int datasetIndex)
    {
        if (_structureDatasets.TryGetValue(dataStructureObject, out var list))
        {
            list.Add(datasetIndex);
        }
        else
        {
            var newList = new List<int>(new[] { datasetIndex });
            _structureDatasets.Add(dataStructureObject, newList);
        }
    }

    public int GetOrAddStructurePosition(IMaintainableObject dataStructureObject)
    {
        if (_structurePosition.TryGetValue(dataStructureObject, out var position))
        {
            return position;
        }
        int index = _structurePosition.Count;
        _structurePosition.Add(dataStructureObject, index);
        return index;
    }    
}