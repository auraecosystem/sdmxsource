// -----------------------------------------------------------------------
// <copyright file="ComponentValueIndex.cs" company="EUROSTAT">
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
using System.Collections.Immutable;
using System.Linq;
using log4net;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Annotation;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Attributes;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class SpecificDataSetStateIndex
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(SpecificDataSetStateIndex));
    private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;
    private readonly string _dimensionAtObservation;
    private readonly bool _isFlat;
    private readonly Dictionary<string, List<string>> _codesForComponentMap = new Dictionary<string, List<string>>(StringComparer.Ordinal);
    private readonly Dictionary<string,int> _dimensionOrder= new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly Dictionary<AttributeAttachmentLevel, Dictionary<string, int>> _attributes = new Dictionary<AttributeAttachmentLevel, Dictionary<string, int>>();
    private readonly Dictionary<string, int> _measureOrder = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly Dictionary<IAnnotation, int> _annotations = new Dictionary<IAnnotation, int>();
    private readonly ImmutableHashSet<string> _complexComponents;
    private readonly Dictionary<string, Dictionary<string, Tuple<ICode, int>>> _codelistItemOrderMap;
    private Dictionary<string,KeyValuePair<IMetadataAttributeObject,IConceptObject>> _metadataAttributes;

    public SpecificDataSetStateIndex(IDataflowObject dataflowObject, IDataStructureObject dataStructureObject, ISdmxObjectRetrievalManager objectRetrievalManager, string dimensionAtObservation, bool isFlat,
        ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, bool allAttributes = false)
    {
        Context = dataflowObject == null ? dataStructureObject : dataflowObject;
        _objectRetrievalManager = objectRetrievalManager;
        _dimensionAtObservation = dimensionAtObservation;
        _isFlat = isFlat;
        BuildDimensionIndex(dataStructureObject, dimensionAtObservation, isFlat);

        this.CurrentDsdSuperObject = superObjectRetrievalManager.GetDataStructureSuperObject(dataStructureObject.AsReference.MaintainableReference);
        SetCurrentMsd(dataStructureObject);
        BuildAttributeIndexes(dataStructureObject, CurrentMsdObject, dimensionAtObservation, allAttributes);

        BuildMeasureIndex(dataStructureObject);
        if (dataflowObject != null)
        {
            AddAnnotations(dataflowObject.Annotations);
        }
        AddAnnotations(dataStructureObject.Annotations);
        AddAnnotations(dataStructureObject.Components.SelectMany(c => c.Annotations));
        AddAnnotations(dataStructureObject.Groups.SelectMany(c => c.Annotations));
        // TODO codelist annotations if needed

        this._complexComponents = dataStructureObject.Attributes.Where(IsComplex)
            .Select(a => a.Id)
            .Union(dataStructureObject.Measures.Where(IsComplex).Select(m => m.Id))
            .ToImmutableHashSet(StringComparer.Ordinal);
        this._codelistItemOrderMap = new Dictionary<string, Dictionary<string, Tuple<ICode, int>>>(StringComparer.Ordinal);
    }

    private void BuildAttributeIndexes(IDataStructureObject dataStructureObject, IMetadataStructureDefinitionObject metadataStructureDefinitionObject, string dimensionAtObservation, bool allAttributes)
    {
        if (allAttributes)
        {
            BuildAttributeIndex(AttributeAttachmentLevel.DataSet, dataStructureObject.DatasetAttributes, dataStructureObject.GetDatasetMetadataAttributes());
            BuildAttributeIndex(AttributeAttachmentLevel.Group, dataStructureObject.GroupAttributes,
                dataStructureObject.GetDimensionGroupMetadataAttributes().Union(dataStructureObject.GetGroupMetadataAttributes()), metadataStructureDefinitionObject.MetadataAttributes);
            // Series to avoid confusion with DimensionGroup property in json
            BuildAttributeIndex(AttributeAttachmentLevel.Null, dataStructureObject.GetSeriesAttributes(dimensionAtObservation), dataStructureObject.GetSeriesMetadataAttributes(dimensionAtObservation));
            BuildAttributeIndex(AttributeAttachmentLevel.Observation, dataStructureObject.GetObservationAttributes(dimensionAtObservation), dataStructureObject.GetObservationMetadataAttributes(dimensionAtObservation));
        }
        else
        {
            BuildAttributeIndex(AttributeAttachmentLevel.DataSet);
            BuildAttributeIndex(AttributeAttachmentLevel.Group);
            // Series to avoid confusion with DimensionGroup property in json
            BuildAttributeIndex(AttributeAttachmentLevel.Null);
            BuildAttributeIndex(AttributeAttachmentLevel.Observation);   
        }
    }

    public IDataStructureSuperObject CurrentDsdSuperObject { get; set; }

    public string[] SeriesDimensions => _isFlat ? [] : BuildOrderedList(_dimensionOrder);
    public string[] ObservationDimensions => _isFlat ? BuildOrderedList(_dimensionOrder) : [_dimensionAtObservation];
    
    public string[] DatasetAttributes => BuildOrderedList(_attributes[AttributeAttachmentLevel.DataSet]);
    /// <summary>
    /// Gets the group attributes. 
    /// Note possible confusion with other formats where dimension group attributes are considered series.
    /// </summary>
    public string[] DimensionGroupAttributes => BuildOrderedList(_attributes[AttributeAttachmentLevel.Group]);
    public string[] SeriesAttributes => BuildOrderedList(_attributes[AttributeAttachmentLevel.Null]);
    public string[] ObservationAttributes => BuildOrderedList(_attributes[AttributeAttachmentLevel.Observation]);
    public IAnnotation[] Annotations => BuildOrderedList(_annotations);
    public string[] Measures => BuildOrderedList(_measureOrder);

    public IMaintainableObject Context { get; }

    /// <summary>
    /// Gets the reported values.
    /// </summary>
    /// <param name="componentId">
    /// The component id.
    /// </param>
    /// <returns>
    /// The reported values.
    /// </returns>
    public IList<string> GetReportedValues(string componentId)
    {
        if (_codesForComponentMap.TryGetValue(componentId, out var values)) 
        {
            return values;
        }
        if (_complexComponents.Contains(componentId)) 
        {
            _log.WarnFormat("No reported values found for complex component '{0}'. Probably wrong method used to write the value.", componentId);
        }
        else 
        {
            _log.WarnFormat("No reported values found for non-complex component '{0}'. Possibly bug.", componentId);
        }
        
        return [];
    }

    /// <summary>
    /// Gets the reported index.
    /// </summary>
    /// <param name="concept">
    /// The concept.
    /// </param>
    /// <param name="code">
    /// The code.
    /// </param>
    /// <returns>
    /// The reported index.
    /// </returns>
    public int GetReportedIndex(string concept, string code)
    {
        return this._codesForComponentMap[concept].IndexOf(code);
    }

    public int GetDimensionCount()
    {
        return this._dimensionOrder.Count + (_isFlat ? 0 : 1);
    }
    
    public int GetDimensionPosition(string dimensionId)
    {
        if (this._dimensionOrder.TryGetValue(dimensionId, out var position))
        {
            return position;
        }

        if (!_isFlat && string.Equals(dimensionId, this._dimensionAtObservation, StringComparison.Ordinal))
        {
            return GetDimensionCount() -1;
        }
        
        throw new ArgumentException($"Unknown dimension ID: {dimensionId}");
    }

    /// <summary>
    /// Gets the attribute position
    /// </summary>
    /// <param name="attachmentLevel">The attachment level.  Note there is mismatch between json and <see cref="AttributeAttachmentLevel"/>
    /// 1. use <see cref="AttributeAttachmentLevel.DataSet"/> for named group attributes that will be placed under <c>DataSet</c>
    /// 2. use <see cref="AttributeAttachmentLevel.Group"/> for named group attributes that will be placed under <c>DimensionGroup</c>
    /// 3. use <see cref="AttributeAttachmentLevel.Null"/> for named group attributes that will be placed under <c>Series</c>
    /// 3. use <see cref="AttributeAttachmentLevel.Observation"/> for named group attributes that will be placed under <c>Observation</c>
    /// </param>
    /// <param name="attributeId">The attribute id</param>
    /// <returns></returns>
    public int? GetAttributePosition(AttributeAttachmentLevel attachmentLevel, string attributeId)
    {
        if (_attributes.TryGetValue(attachmentLevel, out var attributes))
        {
            if (attributes.TryGetValue(attributeId, out var position))
            {
                return position;
            }
        }

        return null;
    }

    /// <summary>
    /// Adds the attribute position
    /// </summary>
    /// <param name="attachmentLevel">The attachment level.  Note there is mismatch between json and <see cref="AttributeAttachmentLevel"/>
    /// 1. use <see cref="AttributeAttachmentLevel.DataSet"/> for named group attributes that will be placed under <c>DataSet</c>
    /// 2. use <see cref="AttributeAttachmentLevel.Group"/> for named group attributes that will be placed under <c>DimensionGroup</c>
    /// 3. use <see cref="AttributeAttachmentLevel.Null"/> for named group attributes that will be placed under <c>Series</c>
    /// 3. use <see cref="AttributeAttachmentLevel.Observation"/> for named group attributes that will be placed under <c>Observation</c>
    /// </param>
    /// <param name="attributeId">The attribute id</param>
    /// <returns></returns>
    public void AddAttributePosition(AttributeAttachmentLevel attachmentLevel, string attributeId)
    {
        if (_attributes.TryGetValue(attachmentLevel, out var attributes))
        {
            if (!attributes.TryGetValue(attributeId, out _))
            {
                int index = attributes.Count;
                attributes.Add(attributeId, index);
            }
        }
    }
    public int? GetMeasurePosition(string measureId)
    {
        if (_measureOrder.TryGetValue(measureId, out var position))
        {
            return position;
        }
        return null;
    }

    public void AddAnnotations(IEnumerable<IAnnotation> annotations)
    {
        int index = _annotations.Count;
        foreach (var annotation in annotations)
        {
            if (!_annotations.ContainsKey(annotation))
            {
                _annotations.Add(annotation, index++);
            } 
        }
    }

    /// <summary>
    /// The store component value for non-complex components.
    /// </summary>
    /// <param name="componentId">
    /// The component id.
    /// </param>
    /// <param name="componentValue">
    /// The component value.
    /// </param>
    /// <param name="isDimension">
    /// Is dimension
    /// </param>
    /// <returns><c>true</c> if the value is stored; else <c>false</c> if the value cannot be stored and must be written</returns>
    public bool StoreComponentValue(string componentId, string componentValue, bool isDimension)
    {
        if (isDimension && SpecialDimensionValue.IsSpecialDimensionValue(componentValue))
        {
            return false;
        }
        
        if (!isDimension && _complexComponents.Contains(componentId))
        {
            return false;
        }
        
        if (!this._codesForComponentMap.TryGetValue(componentId, out var valueList))
        {
            _codesForComponentMap.Add(componentId, valueList = new List<string>());
        }
        if (!valueList.Contains(componentValue))
        {
            valueList.Add(componentValue);
        }
        
        return true;
    }


    public int GetAnnotationIndex(IAnnotation annotation)
    {
        if (_annotations.TryGetValue(annotation, out var index))
        {
            return index;
        }
        
        index = _annotations.Count;
        _annotations.Add(annotation, index);
        return index;
    }
    
    public Tuple<ICode, int> FindCodelistItemByValue(ICodelistSuperObject codelist, string code)
    {
        if (codelist == null || string.IsNullOrEmpty(code))
        {
            return null;
        }

        if(!_codelistItemOrderMap.TryGetValue(codelist.Id, out var order))
        {
            order = codelist.BuiltFrom.Items
                .Select((c, i) => new Tuple<ICode, int>(c, i))
                .ToDictionary(x => x.Item1.Id, x => x, StringComparer.Ordinal);

            _codelistItemOrderMap.Add(codelist.Id, order);
        }

        return order.TryGetValue(code, out var value) ? value : null;
    }
   private void SetCurrentMsd(IDataStructureObject dsd)
    {
        if (this._objectRetrievalManager == null)
        {
            return;
        }

        var msdReference = GetMsdReference(dsd);

        if (msdReference == null)
        {
            return;
        }

        var msd = _objectRetrievalManager.GetMaintainableObject<IMetadataStructureDefinitionObject>(msdReference);

        if (msd == null)
        {
            throw new SdmxNoResultsException(
                "Can not read dataset, the data set references the MSD '" + msdReference.MaintainableUrn + "' which could not be resolved");
        }

        this.SetCurrentMsd(msd);
    }

    private static IStructureReference GetMsdReference(IDataStructureObject dsd)
    {
        if (dsd.MetadataStructure != null)
        {
            return dsd.MetadataStructure;
        }
        
        if (dsd.Annotations.Any())
        {
            var msdAnnotation = dsd.Annotations.FirstOrDefault(x => AnnotationConstant.Metadata.Equals(x.Type, StringComparison.OrdinalIgnoreCase));
            
            if (!string.IsNullOrEmpty(msdAnnotation?.Title))
            {
                return new StructureReferenceImpl(msdAnnotation.Title);
            }
        }

        return null;
    }

    /// <summary>
    /// Sets Msd related to current DSD
    /// </summary>
    /// <param name="msd"></param>
    private void SetCurrentMsd([ValidatedNotNull] IMetadataStructureDefinitionObject msd)
    {
        this.CurrentMsdObject = msd ?? throw new ArgumentNullException(nameof(msd));
        this._metadataAttributes = new Dictionary<string, KeyValuePair<IMetadataAttributeObject, IConceptObject>>();
        
        var conceptSchemes = new Dictionary<string, IConceptSchemeObject>();
        
        foreach (var metadataAttribute in msd.MetadataAttributes)
        {
            var metaAttributeId = metadataAttribute.GetFullIdPath(false);
        
            if (!conceptSchemes.TryGetValue(metadataAttribute.ConceptRef.MaintainableUrn.AbsoluteUri, out var conceptScheme))
            {
                conceptScheme = (IConceptSchemeObject) this._objectRetrievalManager.GetMaintainableObject(metadataAttribute.ConceptRef);
                conceptSchemes.Add(metadataAttribute.ConceptRef.MaintainableUrn.AbsoluteUri, conceptScheme);
            }
        
            var meta = new KeyValuePair<IMetadataAttributeObject, IConceptObject>(
                metadataAttribute, 
                conceptScheme.GetItemById(metadataAttribute.ConceptRef.FullId)
            );

            if (!_codesForComponentMap.ContainsKey(metaAttributeId))
            {
                this._codesForComponentMap.Add(metaAttributeId, new List<string>());
            }

            this._metadataAttributes.Add(metaAttributeId, meta);
        }
    }

    public IMetadataStructureDefinitionObject CurrentMsdObject { get; set; }

    public Dictionary<string, KeyValuePair<IMetadataAttributeObject, IConceptObject>> MetadataAttributes => _metadataAttributes;

    public bool IsFlat => _isFlat;

    public bool IsComplex(IComponent a)
    {
        return DataStructureUtil.IsArray(a) || a.IsMultilingual;
    }

    private void BuildMeasureIndex(IDataStructureObject dataStructureObject)
    {
        int index = 0;
        foreach (var measure in dataStructureObject.Measures)
        {
            _codesForComponentMap.Add(measure.Id, new List<string>());
            _measureOrder.Add(measure.Id, index++);
        }
    }

    private void BuildAttributeIndex(AttributeAttachmentLevel attachmentLevel)
    {
        Dictionary<string, int> attributeIndexes = new Dictionary<string, int>(StringComparer.Ordinal);
        _attributes.Add(attachmentLevel, attributeIndexes);
    }
    private void BuildAttributeIndex(AttributeAttachmentLevel attachmentLevel, IEnumerable<IAttributeObject> attributeObjects, IEnumerable<IMetadataAttributeUsage> metadataAttributeUsages, IEnumerable<IMetadataAttributeObject> metadataAttributeObjects = null)
    {
        int attributeIndex = 0;
        Dictionary<string, int> attributeIndexes = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var attribute in attributeObjects)
        {
            _codesForComponentMap.Add(attribute.Id, new List<string>());
            attributeIndexes.Add(attribute.Id, attributeIndex++);
        }

        if (metadataAttributeUsages != null)
        {
            foreach (var attribute in metadataAttributeUsages)
            {
                _codesForComponentMap.Add(attribute.MetadataAttributeReference, new List<string>());
                attributeIndexes.Add(attribute.MetadataAttributeReference, attributeIndex++);
            }
        }
        else if (metadataAttributeObjects != null)
        {
            // OECD extension write metadata-attributes at Group level
             foreach (var attribute in metadataAttributeObjects)
             {
                 _codesForComponentMap.Add(attribute.GetFullIdPath(false), new List<string>());
                 attributeIndexes.Add(attribute.GetFullIdPath(false), attributeIndex++);
             }           
        }
        
        _attributes.Add(attachmentLevel, attributeIndexes);
    }

    private static T[] BuildOrderedList<T>(Dictionary<T, int> dictionary)
    {
        var orderedList = new T[dictionary.Count];
        foreach (var entry in dictionary)
        {
            orderedList[entry.Value] = entry.Key;
        }

        return orderedList;
    }
    
    private void BuildDimensionIndex(IDataStructureObject dataStructureObject, string dimensionAtObservation, bool isFlat)
    {
        int index = 0;
        foreach (var dimension in dataStructureObject.GetDimensions())
        {
            _codesForComponentMap.Add(dimension.Id, new List<string>());
            if (!string.Equals(dimension.Id, dimensionAtObservation, StringComparison.Ordinal))
            {
                _dimensionOrder.Add(dimension.Id, index++);
            }
        }

        if (isFlat)
        {
            // store the effective dimension at observation at the same level as the other dimensions
            _dimensionOrder.Add(dimensionAtObservation, index);
        }
    }

    internal void StoreComponentOnly(IKeyValue keyValue)
    {
        if (!this._codesForComponentMap.ContainsKey(keyValue.Concept))
        {
            _codesForComponentMap.Add(keyValue.Concept, new List<string>());
        }
    }
}