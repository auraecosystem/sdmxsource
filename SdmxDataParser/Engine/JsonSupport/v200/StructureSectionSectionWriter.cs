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

    private readonly IList<IFooterMessage> _errors = new List<IFooterMessage>();
    private readonly ISet<string> _missingCodelistCodes = new HashSet<string>(StringComparer.Ordinal);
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
        foreach (var structure in this._datasetStructureIndex.StructureComponentValueIndices)
        {
            _jsonGenerator.WriteStartObject();

            CommonWriter.WriteLocalizedText("name", "names", structure.Value.Context.Names, this._jsonGenerator, _translator, true);
            CommonWriter.WriteLocalizedText("description", "descriptions", structure.Value.Context.Descriptions, this._jsonGenerator, _translator);

            WriteLink(structure);
            this.WriteStructureDimensions(structure.Value);
            this.WriteStructureAttributes(structure.Value);
            this.WriteStructureAnnotations(structure.Value);
            this.WriteStructureMeasures(structure.Value);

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
        this._jsonGenerator.WriteObjectFieldStart("measures");
        this._jsonGenerator.WriteArrayFieldStart("observation");
        foreach (var measure in value.Measures)
        {
            var superObject = value.CurrentDsdSuperObject.GetComponentById(measure);
            WriteComponent(superObject, -1, value);
        }
        this._jsonGenerator.WriteEndArray();
        this._jsonGenerator.WriteEndObject();
    }

    private void WriteStructureAnnotations(SpecificDataSetStateIndex structureValue)
    {

        this._jsonGenerator.WriteArrayFieldStart("annotations");

        var annotations = structureValue.Annotations;
        foreach (var annotation in annotations)
        {
            this.WriteAnnotation(annotation);
        }

        this._jsonGenerator.WriteEndArray();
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
        this._jsonGenerator.WriteStartObject();

        if (annotation.Id != null)
        {
            this._jsonGenerator.WriteStringField("id", annotation.Id);
        }

        if (annotation.Title != null)
        {
            this._jsonGenerator.WriteStringField("title", annotation.Title);
        }

        if (annotation.Type != null)
        {
            this._jsonGenerator.WriteStringField("type", annotation.Type);
        }

        if (annotation.Value != null)
        {
            this._jsonGenerator.WriteStringField("value", annotation.Value.ToString());
        }

        if (ObjectUtil.ValidCollection(annotation.Urls))
        {
            _jsonGenerator.WriteArrayFieldStart("links");
            foreach (var annotationUrl in annotation.Urls)
            {
                _jsonGenerator.WriteStartObject();
                this._jsonGenerator.WriteStringField("uri", annotationUrl.Uri.ToString());
                this._jsonGenerator.WriteStringField("hreflang", annotationUrl.Locale);
                _jsonGenerator.WriteEndObject();
            }

            _jsonGenerator.WriteEndArray();
        }
        else if (annotation.Uri != null)
        {
            // TODO uri not part of SDMX-JSON 2.0.0 schema
            _jsonGenerator.WriteArrayFieldStart("links");
            _jsonGenerator.WriteStartObject();
            this._jsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            _jsonGenerator.WriteEndObject();
            _jsonGenerator.WriteEndArray();
        }

        CommonWriter.WriteLocalizedText("text", "texts", annotation.Text, this._jsonGenerator, _translator);
        _log.Debug("{/}");
        this._jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes structure/attributes/dataSet node
    /// </summary>
    /// <param name="specificDataSetStateIndex"></param>
    private void WriteStructureDatasetAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        this._jsonGenerator.WriteArrayFieldStart("dataSet");
        foreach (var attr in specificDataSetStateIndex.DatasetAttributes)
        {
            if (specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attr) is IAttributeSuperObject superAttr)
            {
                this.WriteComponent(superAttr, -1, specificDataSetStateIndex);
            }
        }
        this._jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes structure/attributes/dimensionGroup node 
    /// </summary>
    private void WriteStructureDimensionGroupAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        this._jsonGenerator.WriteArrayFieldStart("dimensionGroup");
        foreach (var attribute in specificDataSetStateIndex.DimensionGroupAttributes)
        {
            if (specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute) is IAttributeSuperObject superAttr)
            {
                this.WriteComponent(superAttr, -1, specificDataSetStateIndex);
            }
            // metadata attribute
            else
            {
                this.WriteMetaAttribute(attribute, specificDataSetStateIndex);
            }
        }
        this._jsonGenerator.WriteEndArray();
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

        this._jsonGenerator.WriteStartObject();
        this._jsonGenerator.WriteStringField("id", metaAttributeId);

        CommonWriter.WriteLocalizedText("name", "names", metaAttribute.Value.Names, this._jsonGenerator, _translator, true);

        this._jsonGenerator.WriteArrayFieldStart("values");

        foreach (var value in specificDataSetStateIndex.GetReportedValues(metaAttributeId))
        {
            this._jsonGenerator.WriteStartObject();
            this._jsonGenerator.WritePropertyName("value");

            var json = CommonWriter.ParseMetaAsJson(value);

            if (json != null)
            {
                this._jsonGenerator.WriteRawValue(json.ToString());
            }
            else
            {
                this._jsonGenerator.WriteString(value);
            }

            this._jsonGenerator.WriteEndObject();
        }

        this._jsonGenerator.WriteEndArray();

        // close meta attribute
        this._jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes the attributes.
    /// </summary>
    private void WriteStructureAttributes(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("{attributes}");
        this._jsonGenerator.WriteObjectFieldStart("attributes");

        this.WriteStructureDatasetAttributes(specificDataSetStateIndex);
        this.WriteStructureDimensionGroupAttributes(specificDataSetStateIndex);

        this._jsonGenerator.WriteArrayFieldStart("series");
        if (!specificDataSetStateIndex.IsFlat)
        {
            foreach (var attribute in specificDataSetStateIndex.SeriesAttributes)
            {
                var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute);
                this.WriteComponent(superObject, -1, specificDataSetStateIndex);
            }
        }
        this._jsonGenerator.WriteEndArray();

        this._jsonGenerator.WriteArrayFieldStart("observation");
        IEnumerable<string> observationAttributes = specificDataSetStateIndex.IsFlat ? specificDataSetStateIndex.SeriesAttributes.Union(specificDataSetStateIndex.ObservationAttributes) : specificDataSetStateIndex.ObservationAttributes;
        foreach (var attribute in observationAttributes)
        {
            var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetComponentById(attribute);
            this.WriteComponent(superObject, -1, specificDataSetStateIndex);
        }
        this._jsonGenerator.WriteEndArray();

        _log.Debug("{/attributes}");
        this._jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Writes the structure.
    /// </summary>
    private void WriteStructureDimensions(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("{dimensions}");
        this._jsonGenerator.WriteObjectFieldStart("dimensions");

        this.WriteDimensionsDataset();
        this.WriteDimensionsSeries(specificDataSetStateIndex);
        this.WriteDimensionsObservation(specificDataSetStateIndex);

        _log.Debug("{/dimensions}");
        this._jsonGenerator.WriteEndObject();
    }

    /// <summary>
    /// Writes the observation array into root -> structure -> dimensions.
    /// </summary>
    private void WriteDimensionsObservation(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("[observation]");
        this._jsonGenerator.WriteArrayFieldStart("observation");

        foreach (var observationDimension in specificDataSetStateIndex.ObservationDimensions)
        {
            var superObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetDimensionById(observationDimension);
            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            this.WriteComponent(superObject, superObject.BuiltFrom.Position - 1, specificDataSetStateIndex);
        }

        _log.Debug("[/observation]");
        this._jsonGenerator.WriteEndArray();
    }
    private void WriteDimensionsSeries(SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        _log.Debug("[series]");
        this._jsonGenerator.WriteArrayFieldStart("series");
        foreach (var dimension in specificDataSetStateIndex.SeriesDimensions)
        {
            var componentSuperObject = specificDataSetStateIndex.CurrentDsdSuperObject.GetDimensionById(dimension);
            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(componentSuperObject, componentSuperObject.BuiltFrom.Position - 1, specificDataSetStateIndex);
        }

        this._jsonGenerator.WriteEndArray();
    }

    /// <summary>
    /// Writes the dataset array into root -> structure -> dimensions.
    /// </summary>
    private void WriteDimensionsDataset()
    {
        this._jsonGenerator.WriteArrayFieldStart("dataSet");
        this._jsonGenerator.WriteEndArray();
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
        this._jsonGenerator.WriteStartObject();
        this._jsonGenerator.WriteStringField("id", component.Id);

        CommonWriter.WriteLocalizedText("name", "names", component.Concept.Names, this._jsonGenerator, _translator, true);

        if (position >= 0)
        {
            this._jsonGenerator.WriteNumberField("keyPosition", position);
        }
        else
        {
            // no position so we assume measure/attribute
            this._jsonGenerator.WriteBooleanField("isMandatory", component.BuiltFrom.Mandatory);
        }

        var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

        this._jsonGenerator.WriteArrayFieldStart("roles");
        this._jsonGenerator.WriteString(component.Concept.Id);
        this._jsonGenerator.WriteEndArray();

        if (component is IAttributeSuperObject attribute)
        {
            WriteAttribute(attribute);
        }

        WriteComponentValues(component, specificDataSetStateIndex, isTime);

        // Component annotations

        if (component.HasAnnotations() || component.Concept.HasAnnotations())
        {
            this._jsonGenerator.WriteArrayFieldStart("annotations");

            if (component.HasAnnotations())
            {
                CommonWriter.WriteAnnotationReferences(component.BuiltFrom.Annotations, this._jsonGenerator, specificDataSetStateIndex);
            }

            if (component.Concept.HasAnnotations())
            {
                CommonWriter.WriteAnnotationReferences(component.Concept.BuiltFrom.Annotations, this._jsonGenerator, specificDataSetStateIndex);
            }

            this._jsonGenerator.WriteEndArray();
        }

        _log.Debug("{/}");
        this._jsonGenerator.WriteEndObject();
    }

    private void WriteComponentValues(IComponentSuperObject component, SpecificDataSetStateIndex specificDataSetStateIndex, bool isTime)
    {
        var allCodes = new List<string>(specificDataSetStateIndex.GetReportedValues(component.Id));

        if (!allCodes.Any())
        {
            this._jsonGenerator.WriteNullField("values");
            return;
        }

        _log.Debug("[values]");
        this._jsonGenerator.WriteArrayFieldStart("values");

        var codelist = isTime ? null : component.GetCodelist(true);
        var map = !isTime && _useHierarchicalCodelists
            ? this._hclDictionary.TryGetValue(component.Id, out var value) ? value : HclSupport.RetrieveCodes(codelist)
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
            this._jsonGenerator.WriteStartObject();

            if (isTime)
            {
                var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                this._jsonGenerator.WriteStringField("start", start);
                this._jsonGenerator.WriteStringField("end", end);
                this._jsonGenerator.WriteStringField("id", currentCode);
                CommonWriter.WriteLocalizedText("name", "names", currentCode, this._jsonGenerator, _translator);
            }
            else
            {
                var code = specificDataSetStateIndex.FindCodelistItemByValue(codelist, currentCode);

                if (code != null)
                {
                    this._jsonGenerator.WriteStringField("id", code.Item1.Id);
                    this._jsonGenerator.WriteNumberField("order", code.Item2);
                    CommonWriter.WriteLocalizedText("name", "names", code.Item1.Names, this._jsonGenerator, _translator, true);

                    if (!string.IsNullOrEmpty(code.Item1.ParentCode))
                    {
                        this._jsonGenerator.WriteStringField("parent", code.Item1.ParentCode);
                    }

                    if (_useHierarchicalCodelists && map != null)
                    {
                        var parents = map.TryGetValue(currentCode, out var hcl)
                            ? hcl.Parents
                            : null;

                        if (parents != null && parents.Any())
                        {
                            this._jsonGenerator.WriteArrayFieldStart("parents");
                            foreach (var p in parents)
                            {
                                this._jsonGenerator.WriteString(p);
                            }
                            this._jsonGenerator.WriteEndArray();
                        }
                    }

                    if (ObjectUtil.ValidCollection(code.Item1.Annotations))
                    {
                        this._jsonGenerator.WriteArrayFieldStart("annotations");
                        CommonWriter.WriteAnnotationReferences(code.Item1.Annotations, this._jsonGenerator, specificDataSetStateIndex);
                        this._jsonGenerator.WriteEndArray();
                    }
                }
                else
                {
                    if (codelist != null)
                    {
                        this._jsonGenerator.WriteStringField("id", currentCode);
                        CommonWriter.WriteLocalizedText("name", "names", currentCode, this._jsonGenerator, _translator);
                    }
                    else
                    {
                        this._jsonGenerator.WriteStringField("value", currentCode);
                    }

                    if (codelist != null &&
                        !string.IsNullOrEmpty(currentCode) &&
                        !this._missingCodelistCodes.Contains(codelist + currentCode) &&
                        SpecialDimensionValue.Values.All(x => !x.DimensionValue.Equals(currentCode, StringComparison.OrdinalIgnoreCase)))
                    {
                        this._missingCodelistCodes.Add(codelist + currentCode);
                        this._errors.Add(new FooterMessageCore("409", Severity.Error, new TextTypeWrapperImpl("en", $"Could not find code '{currentCode}' in codelist '{codelist}'", null)));
                    }
                }
            }

            _log.Debug("{/}");
            this._jsonGenerator.WriteEndObject();
        }

        _log.Debug("[/values]");
        this._jsonGenerator.WriteEndArray();
    }

    private void WriteAttribute(IAttributeSuperObject attribute)
    {
        this._jsonGenerator.WriteObjectFieldStart("relationship");


        if (attribute.AttachmentLevel == AttributeAttachmentLevel.DataSet)
        {
            this._jsonGenerator.WriteObjectFieldStart("dataflow");
            this._jsonGenerator.WriteEndObject();
        }
        else if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup)
        {
            this._jsonGenerator.WriteArrayFieldStart("dimensions");

            foreach (var dimension in attribute.DimensionReferences)
            {
                this._jsonGenerator.WriteString(dimension);
            }

            this._jsonGenerator.WriteEndArray();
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

            this._jsonGenerator.WriteArrayFieldStart("dimensions");

            foreach (var dimension in group.DimensionRefs)
            {
                this._jsonGenerator.WriteString(dimension);
            }

            this._jsonGenerator.WriteEndArray();
        }
        else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Observation)
        {
            this._jsonGenerator.WriteObjectFieldStart("observation");
            this._jsonGenerator.WriteEndObject();
        }

        this._jsonGenerator.WriteEndObject();
    }
}