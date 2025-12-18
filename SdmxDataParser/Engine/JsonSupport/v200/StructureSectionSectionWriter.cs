// -----------------------------------------------------------------------
// <copyright file="StructureSectionSectionWriter.cs" company="EUROSTAT">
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

using System;
using System.Collections.Generic;
using System.Linq;
using Io.Sdmx.Format.Json.Util;
using Io.Sdmx.Utils.Sdmx.Xs;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;
using static Io.Sdmx.Format.Json.Util.SdmxJsonStaticHelper;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class StructureSectionSectionWriter
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(StructureSectionSectionWriter));
    private readonly JsonGenerator _jsonGenerator;
    private readonly DatasetStructureIndex _datasetStructureIndex;
    private readonly ITranslator _translator;

    private readonly List<IFooterMessage> _errors = new List<IFooterMessage>();
    private readonly HashSet<string> _missingCodelistCodes = new HashSet<string>(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, HclSupport.HclCode>> _hclDictionary;
    private readonly bool _useHierarchicalCodelists;

    public IList<IFooterMessage> Errors => _errors;


    public StructureSectionSectionWriter(JsonGenerator jsonGenerator, DatasetStructureIndex datasetStructureIndex, ITranslator translator, Dictionary<string, Dictionary<string, HclSupport.HclCode>> hclDictionary, bool useHierarchicalCodelists)
    {
        _jsonGenerator = jsonGenerator;
        _datasetStructureIndex = datasetStructureIndex;
        _translator = translator;
        _hclDictionary = hclDictionary;
        _useHierarchicalCodelists = useHierarchicalCodelists;
    }

    public void WriteStructures()
    {
        _jsonGenerator.WriteArrayFieldStart("structures");
        foreach (var structure in _datasetStructureIndex.StructureComponentValueIndices)
        {
            _jsonGenerator.WriteStartObject();

            CommonWriter.WriteLocalizedText("name", "names", structure.Value.Context.Names, _jsonGenerator, _translator, true);
            CommonWriter.WriteLocalizedText("description", "descriptions", structure.Value.Context.Descriptions, _jsonGenerator, _translator);

            WriteLink(structure);
            WriteStructureDimensions(structure.Value);
            WriteStructureAttributes(structure.Value);
            WriteStructureAnnotations(structure.Value);
            WriteStructureMeasures(structure.Value);

            _jsonGenerator.WriteArrayFieldStart("dataSets");
            var datasets = _datasetStructureIndex.GetDatasetsForStructure(structure.Key);
            foreach (var dataset in datasets)
            {
                _jsonGenerator.WriteNumber(dataset);
            }

            _jsonGenerator.WriteEndArray();
            _jsonGenerator.WriteEndObject();
        }

        _jsonGenerator.WriteEndArray();
    }

    private void WriteLink(KeyValuePair<IMaintainableObject, SpecificDataSetStateIndex> structure)
    {
        var dsd = structure.Value.Context;
        var rel = dsd.StructureType.UrnPackage;
        var link = new LinkObject(rel, null, null, URN.GetInstance(dsd.Urn), null);
        SdmxJsonStaticHelper.WriteLinks(new[] { link }, _jsonGenerator, true);
    }

    private void WriteStructureMeasures(SpecificDataSetStateIndex value)
    {
        _jsonGenerator.WriteObjectFieldStart("measures");
        _jsonGenerator.WriteArrayFieldStart("observation");
        foreach (var measure in value.Measures)
        {
            var superObject = value.CurrentDsdSuperObject.GetComponentById(measure);
            WriteComponent(superObject, -1, value);
        }
        _jsonGenerator.WriteEndArray();
        _jsonGenerator.WriteEndObject();
    }

    private void WriteStructureAnnotations(SpecificDataSetStateIndex structureValue)
    {

        _jsonGenerator.WriteArrayFieldStart("annotations");

        var annotations = structureValue.Annotations;
        foreach (var annotation in annotations)
        {
            WriteAnnotation(annotation);
        }

        _jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes annotation object to structure/annotations, this object is referenced by index from other artifacts
    /// https://github.com/sdmx-twg/sdmx-json/blob/master/data-message/docs/1-sdmx-json-field-guide.md#annotation
    /// </summary>
    /// <param name="annotation">
    /// The annotation.
    /// </param>
    private void WriteAnnotation(IAnnotation annotation)
    {
        _log.Debug("{}");
        _jsonGenerator.WriteStartObject();

        if (annotation.Id != null)
        {
            _jsonGenerator.WriteStringField("id", annotation.Id);
        }

        if (annotation.Title != null)
        {
            _jsonGenerator.WriteStringField("title", annotation.Title);
        }

        if (annotation.Type != null)
        {
            _jsonGenerator.WriteStringField("type", annotation.Type);
        }

        if (annotation.Value != null)
        {
            _jsonGenerator.WriteStringField("value", annotation.Value.ToString());
        }

        if (ObjectUtil.ValidCollection(annotation.Urls))
        {
            _jsonGenerator.WriteArrayFieldStart("links");
            foreach (var annotationUrl in annotation.Urls)
            {
                _jsonGenerator.WriteStartObject();
                _jsonGenerator.WriteStringField("uri", annotationUrl.Uri.ToString());
                _jsonGenerator.WriteStringField("hreflang", annotationUrl.Locale);
                _jsonGenerator.WriteEndObject();
            }

            _jsonGenerator.WriteEndArray();
        }
        else if (annotation.Uri != null)
        {
            // TODO uri not part of SDMX-JSON 2.0.0 schema
            _jsonGenerator.WriteArrayFieldStart("links");
            _jsonGenerator.WriteStartObject();
            _jsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            _jsonGenerator.WriteEndObject();
            _jsonGenerator.WriteEndArray();
        }

        CommonWriter.WriteLocalizedText("text", "texts", annotation.Text, _jsonGenerator, _translator);
        _log.Debug("{/}");
        _jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes structure/attributes/dataSet node
    /// </summary>
    /// <param name="specificDataSetStateIndex"></param>
    private void WriteStructureDatasetAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _jsonGenerator.WriteArrayFieldStart("dataSet");
        foreach (var attr in specificDataSetStateIndex.DatasetAttributes)
        {
            if (specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attr) is IAttributeSuperObject superAttr)
            {
                WriteComponent(superAttr, -1, specificDataSetStateIndex);
            }
        }
        _jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes structure/attributes/dimensionGroup node 
    /// </summary>
    private void WriteStructureDimensionGroupAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _jsonGenerator.WriteArrayFieldStart("dimensionGroup");
        foreach (var attribute in specificDataSetStateIndex.DimensionGroupAttributes)
        {
            if (specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute) is IAttributeSuperObject superAttr)
            {
                WriteComponent(superAttr, -1, specificDataSetStateIndex);
            }
            // metadata attribute
            else
            {
                WriteMetaAttribute(attribute, specificDataSetStateIndex);
            }
        }
        _jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes metadata attribute node
    /// </summary>
    /// <param name="metaAttributeId"></param>
    /// <param name="specificDataSetStateIndex"></param>
    private void WriteMetaAttribute(string metaAttributeId, SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        if (!specificDataSetStateIndex.MetadataAttributes.TryGetValue(metaAttributeId, out var metaAttribute))
        {
            throw new InvalidOperationException($"Unknown metadata attribute `{metaAttributeId}`");
        }

        _jsonGenerator.WriteStartObject();
        _jsonGenerator.WriteStringField("id", metaAttributeId);

        CommonWriter.WriteLocalizedText("name", "names", metaAttribute.Value.Names, _jsonGenerator, _translator, true);

        _jsonGenerator.WriteArrayFieldStart("values");

        foreach (var value in specificDataSetStateIndex.GetReportedValues(metaAttributeId))
        {
            _jsonGenerator.WriteStartObject();
            _jsonGenerator.WritePropertyName("value");

            var json = CommonWriter.ParseMetaAsJson(value);

            if (json != null)
            {
                _jsonGenerator.WriteRawValue(json.ToString());
            }
            else
            {
                _jsonGenerator.WriteString(value);
            }

            _jsonGenerator.WriteEndObject();
        }

        _jsonGenerator.WriteEndArray();

        // close meta attribute
        _jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes the attributes.
    /// </summary>
    private void WriteStructureAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("{attributes}");
        _jsonGenerator.WriteObjectFieldStart("attributes");

        WriteStructureDatasetAttributes(specificDataSetStateIndex);
        WriteStructureDimensionGroupAttributes(specificDataSetStateIndex);

        _jsonGenerator.WriteArrayFieldStart("series");
        if (!specificDataSetStateIndex.IsFlat)
        {
            foreach (var attribute in specificDataSetStateIndex.SeriesAttributes)
            {
                var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute);
                WriteComponent(superObject, -1, specificDataSetStateIndex);
            }
        }
        _jsonGenerator.WriteEndArray();

        _jsonGenerator.WriteArrayFieldStart("observation");
        IEnumerable<string> observationAttributes = specificDataSetStateIndex.IsFlat ? specificDataSetStateIndex.SeriesAttributes.Union(specificDataSetStateIndex.ObservationAttributes) : specificDataSetStateIndex.ObservationAttributes;
        foreach (var attribute in observationAttributes)
        {
            var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute);
            WriteComponent(superObject, -1, specificDataSetStateIndex);
        }
        _jsonGenerator.WriteEndArray();

        _log.Debug("{/attributes}");
        _jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes the structure.
    /// </summary>
    private void WriteStructureDimensions(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("{dimensions}");
        _jsonGenerator.WriteObjectFieldStart("dimensions");

        WriteDimensionsDataset();
        WriteDimensionsSeries(specificDataSetStateIndex);
        WriteDimensionsObservation(specificDataSetStateIndex);

        _log.Debug("{/dimensions}");
        _jsonGenerator.WriteEndObject();
    }

    /// <summary>
    /// Writes the observation array into root -> structure -> dimensions.
    /// </summary>
    private void WriteDimensionsObservation(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("[observation]");
        _jsonGenerator.WriteArrayFieldStart("observation");

        foreach (var observationDimension in specificDataSetStateIndex.ObservationDimensions)
        {
            var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetDimensionById(observationDimension);
            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(superObject, superObject.BuiltFrom.Position - 1, specificDataSetStateIndex);
        }

        _log.Debug("[/observation]");
        _jsonGenerator.WriteEndArray();
    }
    private void WriteDimensionsSeries(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("[series]");
        _jsonGenerator.WriteArrayFieldStart("series");
        foreach (var dimension in specificDataSetStateIndex.SeriesDimensions)
        {
            var componentSuperObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetDimensionById(dimension);
            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(componentSuperObject, componentSuperObject.BuiltFrom.Position - 1, specificDataSetStateIndex);
        }

        _jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes the dataset array into root -> structure -> dimensions.
    /// </summary>
    private void WriteDimensionsDataset()
    {
        _jsonGenerator.WriteArrayFieldStart("dataSet");
        _jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes a component.
    /// </summary>
    /// <param name="component">
    /// The component.
    /// </param>
    /// <param name="position">
    /// The position.
    /// </param>
    /// <param name="specificDataSetStateIndex"></param>
    private void WriteComponent(IComponentSuperObject component, int position, SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        if (component == null)
        {
            throw new ArgumentNullException(nameof(component));
        }

        _log.Debug("{}");
        _jsonGenerator.WriteStartObject();
        _jsonGenerator.WriteStringField("id", component.Id);

        CommonWriter.WriteLocalizedText("name", "names", component.Concept.Names, _jsonGenerator, _translator, true);

        if (position >= 0)
        {
            _jsonGenerator.WriteNumberField("keyPosition", position);
        }
        else
        {
            // no position so we assume measure/attribute
            _jsonGenerator.WriteBooleanField("isMandatory", component.BuiltFrom.Mandatory);
        }

        var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

        _jsonGenerator.WriteArrayFieldStart("roles");
        _jsonGenerator.WriteString(component.Concept.Id);
        _jsonGenerator.WriteEndArray();

        if (component is IAttributeSuperObject attribute)
        {
            WriteAttribute(attribute);
        }

        WriteComponentValues(component, specificDataSetStateIndex, isTime);

        // Component annotations

        if (component.HasAnnotations() || component.Concept.HasAnnotations())
        {
            _jsonGenerator.WriteArrayFieldStart("annotations");

            if (component.HasAnnotations())
            {
                CommonWriter.WriteAnnotationReferences(component.BuiltFrom.Annotations, _jsonGenerator, specificDataSetStateIndex);
            }

            if (component.Concept.HasAnnotations())
            {
                CommonWriter.WriteAnnotationReferences(component.Concept.BuiltFrom.Annotations, _jsonGenerator, specificDataSetStateIndex);
            }

            _jsonGenerator.WriteEndArray();
        }

        _log.Debug("{/}");
        _jsonGenerator.WriteEndObject();
    }

    private void WriteComponentValues(IComponentSuperObject component, SpecificDataSetStateIndex specificDataSetStateIndex, bool isTime)
    {
        var allCodes = new List<string>(specificDataSetStateIndex.GetReportedValues(component.Id));

        if (allCodes.Count == 0)
        {
            _jsonGenerator.WriteNullField("values");
            return;
        }

        _log.Debug("[values]");
        _jsonGenerator.WriteArrayFieldStart("values");

        var codelist = isTime ? null : component.GetCodelist(true);
        var map = !isTime && _useHierarchicalCodelists
            ? _hclDictionary.TryGetValue(component.Id, out var value) ? value : HclSupport.RetrieveCodes(codelist)
            : null;

        if (map != null)
        {
            var hash = new HashSet<string>(allCodes);
            var notReportedCodes = new List<string>();

            foreach (var p in allCodes.SelectMany(currentCode => HclSupport.GetAllParents(map, currentCode)))
            {
                if (hash.Add(p))
                {
                    notReportedCodes.Add(p);
                }
            }

            allCodes.AddRange(notReportedCodes);
        }

        foreach (var currentCode in allCodes)
        {
            _log.Debug("{}");
            _jsonGenerator.WriteStartObject();

            if (isTime)
            {
                var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                _jsonGenerator.WriteStringField("start", start);
                _jsonGenerator.WriteStringField("end", end);
                _jsonGenerator.WriteStringField("id", currentCode);
                CommonWriter.WriteLocalizedText("name", "names", currentCode, _jsonGenerator, _translator);
            }
            else
            {
                var code = specificDataSetStateIndex.FindCodelistItemByValue(codelist, currentCode);

                if (code != null)
                {
                    _jsonGenerator.WriteStringField("id", code.Item1.Id);
                    _jsonGenerator.WriteNumberField("order", code.Item2);
                    CommonWriter.WriteLocalizedText("name", "names", code.Item1.Names, _jsonGenerator, _translator, true);

                    if (!string.IsNullOrEmpty(code.Item1.ParentCode))
                    {
                        _jsonGenerator.WriteStringField("parent", code.Item1.ParentCode);
                    }

                    if (_useHierarchicalCodelists && map != null)
                    {
                        var parents = map.TryGetValue(currentCode, out var hcl)
                            ? hcl.Parents
                            : null;

                        if (parents != null && parents.Count > 0)
                        {
                            _jsonGenerator.WriteArrayFieldStart("parents");
                            foreach (var p in parents)
                            {
                                _jsonGenerator.WriteString(p);
                            }
                            _jsonGenerator.WriteEndArray();
                        }
                    }

                    if (ObjectUtil.ValidCollection(code.Item1.Annotations))
                    {
                        _jsonGenerator.WriteArrayFieldStart("annotations");
                        CommonWriter.WriteAnnotationReferences(code.Item1.Annotations, _jsonGenerator, specificDataSetStateIndex);
                        _jsonGenerator.WriteEndArray();
                    }
                }
                else
                {
                    if (codelist != null)
                    {
                        _jsonGenerator.WriteStringField("id", currentCode);
                        CommonWriter.WriteLocalizedText("name", "names", currentCode, _jsonGenerator, _translator);
                    }
                    else
                    {
                        _jsonGenerator.WriteStringField("value", currentCode);
                    }

                    if (codelist != null &&
                        !string.IsNullOrEmpty(currentCode) &&
                        !_missingCodelistCodes.Contains(codelist + currentCode) &&
                        SpecialDimensionValue.Values.All(x => !x.DimensionValue.Equals(currentCode, StringComparison.OrdinalIgnoreCase)))
                    {
                        _missingCodelistCodes.Add(codelist + currentCode);
                        _errors.Add(new FooterMessageCore("409", Severity.Error, new TextTypeWrapperImpl("en", $"Could not find code '{currentCode}' in codelist '{codelist}'", null)));
                    }
                }
            }

            _log.Debug("{/}");
            _jsonGenerator.WriteEndObject();
        }

        _log.Debug("[/values]");
        _jsonGenerator.WriteEndArray();
    }

    private void WriteAttribute(IAttributeSuperObject attribute)
    {
        _jsonGenerator.WriteObjectFieldStart("relationship");


        if (attribute.AttachmentLevel == AttributeAttachmentLevel.DataSet)
        {
            _jsonGenerator.WriteObjectFieldStart("dataflow");
            _jsonGenerator.WriteEndObject();
        }
        else if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup)
        {
            _jsonGenerator.WriteArrayFieldStart("dimensions");

            foreach (var dimension in attribute.DimensionReferences)
            {
                _jsonGenerator.WriteString(dimension);
            }

            _jsonGenerator.WriteEndArray();
        }
        else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Group)
        {
            // TODO this
            var dsd = attribute.BuiltFrom.IdentifiableParent.IdentifiableParent as IDataStructureObject;

            if (dsd == null)
            {
                throw new ArgumentException($"Missing DSD of attribute {attribute.BuiltFrom.GetFullIdPath(true)}");
            }
            var group = dsd.Groups.FirstOrDefault(g => g.Id.Equals(attribute.AttachmentGroup, StringComparison.OrdinalIgnoreCase));

            if (group == null)
            {
                throw new ArgumentException($"Missing Group ({attribute.AttachmentGroup}) of attribute {attribute.BuiltFrom.GetFullIdPath(true)}");
            }

            _jsonGenerator.WriteArrayFieldStart("dimensions");

            foreach (var dimension in group.DimensionRefs)
            {
                _jsonGenerator.WriteString(dimension);
            }

            _jsonGenerator.WriteEndArray();
        }
        else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Observation)
        {
            _jsonGenerator.WriteObjectFieldStart("observation");
            _jsonGenerator.WriteEndObject();
        }

        _jsonGenerator.WriteEndObject();
    }
}