// -----------------------------------------------------------------------
// <copyright file="AbstractJsonDataWriter.cs" company="EUROSTAT">
//   Date Created : 2016-08-17
//   Copyright (c) 2012, 2016 by the European Union. 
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
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Io.Sdmx.Utils.Json;
using log4net;
using Newtonsoft.Json.Linq;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    /// <summary>
    /// Abstract JsonDataWriter class.
    /// </summary>
    public abstract class AbstractJsonV20DataWriter : DatasetInfoDataWriterEngine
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

        private readonly bool _useHierarchicalCodelists;

        /// <summary>
        /// The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly Dictionary<string, Dictionary<string, Tuple<ICode, int>>> _codelistItemOrderMap;
        private readonly List<IAnnotation> _annotations;
        private readonly List<IFooterMessage> _errors;
        private readonly HashSet<string> _missingCodelistCodes;
        private int _structureIndex = -1;
        private int _datasetIndex = -1;
        private List<int> _currentStructureDatasets;

        /// <summary>
        /// Flag indicating whether the dataset header was already written to JSON file
        /// </summary>
        protected bool jsonDatasetHeaderWritten;

        /// <summary>
        /// Flag indicating whether a dataset object was started in JSON result (and should be closed)
        /// </summary>
        protected bool jsonDatasetStarted;

        /// <summary>
        /// Flag indicating whether the JSON representation of the measure type (ie. text type) is string
        /// </summary>
        protected bool isPrimaryMeasureStringType;

        /// <summary>
        /// The group attribute array started
        /// </summary>
        private bool _groupAttributeArrayStarted;


        private bool _isGroupKeyAnnotations = false;

        /// <summary>
        /// Storage for group keys
        /// </summary>
        private List<GroupAttributeKey> _groupKeys;

        /// <summary>
        /// 
        /// </summary>
        protected Dictionary<string, int> _groupAttributes;
        private Dictionary<string, KeyValuePair<IMetadataAttributeObject, IConceptObject>> _metadataAttributes;
        private Dictionary<string, Dictionary<string, HclSupport.HclCode>> _hclDictionary;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractJsonDataWriter"/> class.
        /// </summary>
        /// <param name="jsonGenerator">
        /// The json generator.
        /// </param>
        /// <param name="superObjectRetrievalManager">
        /// The superObjectRetrievalManager.
        /// </param>
        /// <param name="objectRetrievalManager">
        /// The objectRetrievalManager.
        /// </param>
        /// <param name="translator">
        /// The translator.
        /// </param>
        /// <param name="useHierarchicalCodelists">Use Hierarchical codelists through dataflow/dsd annotation</param>
        protected AbstractJsonV20DataWriter(
            JsonGenerator jsonGenerator, 
            ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, 
            ISdmxObjectRetrievalManager objectRetrievalManager, 
            ITranslator translator,
            bool useHierarchicalCodelists
        ) : base(superObjectRetrievalManager, objectRetrievalManager)
        {
            _codelistItemOrderMap = new Dictionary<string, Dictionary<string, Tuple<ICode, int>>>();
            _annotations = new List<IAnnotation>();
            _errors = new List<IFooterMessage>();
            _missingCodelistCodes = new HashSet<string>();
            _groupKeys = new List<GroupAttributeKey>();
            _groupAttributes = new Dictionary<string, int>();

            JsonGenerator = jsonGenerator;
            Translator = translator;
            StructureJson = new StringWriter();
            StructureJsonGenerator = new JsonGenerator(StructureJson);
            _useHierarchicalCodelists = useHierarchicalCodelists;

            jsonDatasetHeaderWritten = false;
            jsonDatasetStarted = false;
        }

        /// <summary>
        /// Gets the translator.
        /// </summary>
        public ITranslator Translator { get;}

        /// <summary>
        /// Gets the current key.
        /// </summary>
        protected string CurrentKey { get; private set; }

        /// <summary>
        /// Main message json generator.
        /// </summary>
        protected JsonGenerator JsonGenerator { get;}

        private StringWriter StructureJson { get; }

        /// <summary>
        /// Structure json generator, injected into JsonGenerator when writer is closed
        /// </summary>
        protected JsonGenerator StructureJsonGenerator { get; }

        /// <summary>
        /// Gets or sets the previous key.
        /// </summary>
        protected string PrevKey { get; set; }

        /// <summary>
        /// Starts a dataset with the data conforming to the DSD.
        /// </summary>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="dsd">
        /// The data structure definition.
        /// </param>
        /// <param name="header">
        /// The header.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            if (!jsonDatasetHeaderWritten)
            {
                _log.Debug("[dataSets]");
                JsonGenerator.WriteObjectFieldStart("data");
                JsonGenerator.WriteArrayFieldStart("dataSets");

                jsonDatasetHeaderWritten = true;
            }

            base.StartDataset(dataflow, dsd, header, null);

            WriteJsonDataSet(header, MergeStructureAnnotations(dataflow?.Annotations, dsd.Annotations));
        }

        /// <summary>
        /// Inits dataset internal objects needed for writer
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dsd"></param>
        protected override void InitDataset(IDataflowObject dataflow, IDataStructureObject dsd)
        {
            if (_isNewDataset)
            {
                base.InitDataset(dataflow, dsd);

                BindHierarchicalCodelists(dataflow, dsd);

                // TextFormat is null when representation is enumeration (codelist)
                var measureTextType = CurrentDsdSuperObject.PrimaryMeasure.TextFormat?.TextType.EnumType;

                isPrimaryMeasureStringType = measureTextType == null || _nonStringTypes.All(t => t != measureTextType);

                _currentStructureDatasets = new List<int>();
                _structureIndex++;
            }

            _currentStructureDatasets.Add(++_datasetIndex);
        }

        /// <summary>
        /// Closes current dataset
        /// </summary>
        protected override void CloseDataSet(bool force)
        {
            if (!jsonDatasetStarted)
            {
                return;
            }

            CloseSeries();
            CloseGroups();

            // Close previous Dataset JSON object
            JsonGenerator.WriteEnd();

            if (force)
            {
                WriteStructure();
            }

            PrevKey = null;
            CurrentKey = null;

            jsonDatasetStarted = false;
            _groupAttributeArrayStarted = false;
            _isGroupKeyAnnotations = false;
            _groupKeys = new List<GroupAttributeKey>();
            _groupAttributes = new Dictionary<string, int>();
        }

        private void WriteJsonDataSet(IDatasetHeader datasetHeader, IList<IAnnotation> annotations)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject();

            jsonDatasetStarted = true;
            JsonGenerator.WriteNumberField("structure", _structureIndex);
            JsonGenerator.WriteStringField("action", (datasetHeader?.Action ?? DatasetActionEnumType.Information).Action);

            if (datasetHeader != null)
            {
                if (datasetHeader.ReportingBeginDate != default(DateTime))
                {
                    JsonGenerator.WriteStringField("reportingBegin", DateUtil.FormatDate(datasetHeader.ReportingBeginDate));
                }

                if (datasetHeader.ReportingEndDate != default(DateTime))
                {
                    JsonGenerator.WriteStringField("reportingEnd", DateUtil.FormatDate(datasetHeader.ReportingEndDate));
                }

                if (datasetHeader.ValidFrom != default(DateTime))
                {
                    JsonGenerator.WriteStringField("validFrom", DateUtil.FormatDate(datasetHeader.ValidFrom));
                }

                if (datasetHeader.ValidTo != default(DateTime))
                {
                    JsonGenerator.WriteStringField("validTo", DateUtil.FormatDate(datasetHeader.ValidTo));
                }

                if (datasetHeader.PublicationYear > 0)
                {
                    JsonGenerator.WriteNumberField("publicationYear", datasetHeader.PublicationYear);
                }

                if (ObjectUtil.ValidString(datasetHeader.PublicationPeriod))
                {
                    JsonGenerator.WriteStringField("publicationPeriod", datasetHeader.PublicationPeriod);
                }

                if (datasetHeader.DataStructureReference != null)
                {
                    JsonGenerator.WriteArrayFieldStart("links");

                    JsonGenerator.WriteStartObject();

                    JsonGenerator.WriteStringField("urn", datasetHeader.DataStructureReference.StructureReference.TargetUrn.ToString());
                    JsonGenerator.WriteStringField("rel", datasetHeader.DataStructureReference.StructureReference.TargetReference.UrnClass);

                    JsonGenerator.WriteEndObject();

                    JsonGenerator.WriteEndArray();
                }
            }

            if (ObjectUtil.ValidCollection(annotations))
            {
                _log.Debug("[annotations]");
                JsonGenerator.WriteArrayFieldStart("annotations");
                WriteAnnotationReferences(annotations, JsonGenerator);
                _log.Debug("[/annotations]");
                JsonGenerator.WriteEndArray();
            }
        }

        public override void WriteGroupKeyValue(string dimensionId, string dimensionValue)
        {
            WriteSeriesKeyValue(dimensionId, dimensionValue);
        }

        protected override void StoreComponentValue(string componentId, string componentValue, bool isDimension)
        {
            if (isDimension && SpecialDimensionValue.IsSpecialDimensionValue(componentValue))
            {
                return;
            }

            base.StoreComponentValue(componentId, componentValue, isDimension);
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            base.StartGroup(groupId, annotations);

            _flushKeyRequired = true;

            if (!_groupAttributeArrayStarted)
            {
                JsonGenerator.WriteObjectFieldStart("dimensionGroupAttributes");

                _groupAttributeArrayStarted = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void CloseGroups()
        {
            if (!_groupAttributeArrayStarted)
            {
                return;
            }

            foreach (var key in _groupKeys)
            {
                JsonGenerator.WriteArrayFieldStart(key.GroupKey);

                var tempArr = new int?[_isGroupKeyAnnotations ? _groupAttributes.Count : key.MaxIndex + 1];

                foreach (var a in key.Attributes)
                {
                    tempArr[a.Key] = a.Value;
                }

                foreach (var attrValue in tempArr)
                {
                    if (attrValue.HasValue)
                    {
                        JsonGenerator.WriteNumber(attrValue.Value);
                    }
                    else
                    {
                        JsonGenerator.WriteNull();
                    }
                }

                if (_isGroupKeyAnnotations && key.Annotations != null)
                {
                    WriteAnnotationReferences(key.Annotations, JsonGenerator);
                }

                JsonGenerator.WriteEndArray();
            }

            // Close dimensionGroupAttributes array
            JsonGenerator.WriteEndObject();

            _groupAttributeArrayStarted = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="annotations"></param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);
            CloseGroups();
        }

        /// <summary>
        /// Closes started series/observations array object.
        /// </summary>
        protected abstract void CloseSeries();

        /// <summary>
        /// Closes last observation written and observations object when series format 
        /// </summary>
        protected abstract void CloseObservations();

        private Tuple<ICode, int> FindCodelistItemByValue(ICodelistSuperObject codelist, string code)
        {
            if (codelist == null || string.IsNullOrEmpty(code))
                return null;

            if(!_codelistItemOrderMap.ContainsKey(codelist.Id))
            {
                var dict = codelist.BuiltFrom.Items
                    .Select((c, i) => new Tuple<ICode, int>(c, i))
                    .ToDictionary(x => x.Item1.Id, x => x);

                _codelistItemOrderMap.Add(codelist.Id, dict);
            }

            return _codelistItemOrderMap[codelist.Id].TryGetValue(code, out var result)
                ? result
                : null;
        }

        /// <summary>
        /// Writes dataset attributes.
        /// </summary>
        /// <param name="datasetAttributes">
        /// The dataset attributes.
        /// </param>
        protected override void WriteDatasetAttributes(IList<IKeyValue> datasetAttributes)
        {
            base.WriteDatasetAttributes(datasetAttributes);

            _log.Debug("[attributes]");
            JsonGenerator.WriteArrayFieldStart("attributes");

            foreach (var attr in CurrentDsdSuperObject.DatasetAttributes)
            {
                var currentKeyValue = datasetAttributes.FirstOrDefault(a => attr.Id == a.Concept);

                if (currentKeyValue == null || string.IsNullOrWhiteSpace(currentKeyValue.Code))
                {
                    JsonGenerator.WriteNull();
                }
                else
                {
                    var reportedIndex = GetReportedIndex(currentKeyValue.Concept, currentKeyValue.Code);
                    JsonGenerator.WriteNumber(reportedIndex);
                }
            }

            _log.Debug("[/attributes]");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the dimensions.
        /// </summary>
        protected abstract void WriteDimensionsDataset();

        /// <summary>
        /// Writes observation value to JSON output
        /// </summary>
        /// <param name="observationValue"></param>
        protected void WriteObservationValue(string observationValue)
        {
            if (observationValue == null || (observationValue.Length == 0 && !isPrimaryMeasureStringType))
            {
                JsonGenerator.WriteNull();
                return;
            }

            if (isPrimaryMeasureStringType || observationValue.Equals(SdmxConstants.MissingDataValue, StringComparison.OrdinalIgnoreCase))
            {
                JsonGenerator.WriteString(observationValue);
                return;
            }

            // numeric observation
            JsonGenerator.WriteRawValue(observationValue.Replace(',', '.'));
        }

        /// <summary>
        /// Writes the observations.
        /// </summary>
        protected abstract void WriteDimensionsObservation();

        /// <summary>
        /// Writes the series.
        /// </summary>
        protected abstract void WriteDimensionsSeries();

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">
        /// The key.
        /// </param>
        protected override void WriteKey(IKeyable key)
        {
            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            

            if (!key.Series)
            {
                _isGroupKeyAnnotations |= key.Annotations != null && key.Annotations.Any();

                var groupKeyArr = new string[_dimensionOrder.Count];

                foreach (var kv in key.Key)
                {
                    groupKeyArr[_dimensionOrder[kv.Concept]] = SpecialDimensionValue.IsSpecialDimensionValue(kv.Code)
                        ? kv.Code
                        : GetReportedIndex(kv.Concept, kv.Code).ToString();
                }

                var groupKey = string.Join(":", groupKeyArr);
                var maxIndex = -1;
                var attrArray = new List<KeyValuePair<int, int>>();

                foreach (var attribute in key.Attributes)
                {
                    if (!_groupAttributes.TryGetValue(attribute.Concept, out var index))
                    {
                        index = _groupAttributes.Count;
                        _groupAttributes.Add(attribute.Concept, index);
                    }

                    if (index > maxIndex)
                    {
                        maxIndex = index;
                    }

                    attrArray.Add(new KeyValuePair<int, int>(index, GetReportedIndex(attribute.Concept, attribute.Code)));
                }

                _groupKeys.Add(new GroupAttributeKey()
                {
                    GroupKey = groupKey,
                    MaxIndex = maxIndex,
                    Attributes = attrArray,
                    Annotations = key.Annotations
                });

                return;
            }

            base.WriteKey(key);

            var sb = new StringBuilder();
            var delimiter = string.Empty;

            foreach (var kv in key.Key.OrderBy(x=>_dimensionOrder[x.Concept]))
            {
                var currentIndex = SpecialDimensionValue.IsSpecialDimensionValue(kv.Code) 
                    ? kv.Code 
                    : GetReportedIndex(kv.Concept, kv.Code).ToString();

                sb.Append(delimiter + currentIndex);
                delimiter = ":";
            }

            if (CurrentKey != null)
            {
                PrevKey = CurrentKey;
            }

            CurrentKey = sb.ToString();
        }

        #region data/structures

        /// <summary>
        /// Writes data/structures node
        /// </summary>
        protected void WriteStructures()
        {
            _log.Debug("{structures}");
            
            JsonGenerator.WritePropertyName("structures");

            StructureJsonGenerator.WriteEndArray();
            StructureJsonGenerator.Flush();

            var json = StructureJson.ToString();

            JsonGenerator.WriteRawValue(json);

            _log.Debug("{/structures}");
        }

        /// <summary>
        /// Writes the structure.
        /// </summary>
        private void WriteStructure()
        {
            if (_structureIndex == 0)
            {
                StructureJsonGenerator.WriteStartArray();
            }

            StructureJsonGenerator.WriteStartObject();

            var df = Dataflow ?? (IMaintainableObject) CurrentDsdSuperObject.BuiltFrom;

            WriteLocalizedText("name", "names", df.Names, StructureJsonGenerator, true);
            WriteLocalizedText("description", "descriptions", df.Descriptions, StructureJsonGenerator);

            WriteStructureDimensions();
            WriteStructureAttributes();
            WriteStructureAnnotations();

            StructureJsonGenerator.WriteArrayFieldStart("dataSets");
            foreach (var index in _currentStructureDatasets)
            {
                StructureJsonGenerator.WriteNumber(index);
            }
            StructureJsonGenerator.WriteEndArray();

            StructureJsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the structure.
        /// </summary>
        protected void WriteStructureDimensions()
        {
            _log.Debug("{dimensions}");
            StructureJsonGenerator.WriteObjectFieldStart("dimensions");

            WriteDimensionsDataset();
            WriteDimensionsSeries();
            WriteDimensionsObservation();

            _log.Debug("{/dimensions}");
            StructureJsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the attributes.
        /// </summary>
        protected abstract void WriteStructureAttributes();

        /// <summary>
        /// Writes structure/attributes/dataSet node
        /// </summary>
        protected virtual void WriteStructureDatasetAttributes()
        {
            StructureJsonGenerator.WriteArrayFieldStart("dataSet");
            foreach (var attr in DataStructureDefinition.DatasetAttributes)
            {
                var superAttr = (IAttributeSuperObject) CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }
            StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes structure/attributes/dimensionGroup node 
        /// </summary>
        protected virtual void WriteStructureDimensionGroupAttributes()
        {
            StructureJsonGenerator.WriteArrayFieldStart("dimensionGroup");
            foreach (var attribute in _groupAttributes.OrderBy(kv => kv.Value))
            {
                var superAttr = CurrentDsdSuperObject.GetComponentById(attribute.Key) as IAttributeSuperObject;

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
                // metadata attribute
                else
                {
                    WriteMetaAttribute(attribute.Key);
                }
            }
            StructureJsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes metadata attribute node
        /// </summary>
        /// <param name="metaAttributeId"></param>
        protected virtual void WriteMetaAttribute(string metaAttributeId)
        {
            if (!_metadataAttributes.TryGetValue(metaAttributeId, out var metaAttribute))
            {
                throw new InvalidOperationException($"Unknown metadata attribute `{metaAttributeId}`");
            }

            StructureJsonGenerator.WriteStartObject();
            StructureJsonGenerator.WriteStringField("id", metaAttributeId);

            WriteLocalizedText("name", "names",  metaAttribute.Value.Names, StructureJsonGenerator, true);

            StructureJsonGenerator.WriteArrayFieldStart("values");
            
            foreach (var value in GetReportedValues(metaAttributeId))
            {
                StructureJsonGenerator.WriteStartObject();
                StructureJsonGenerator.WritePropertyName("value");

                var json = ParseMetaAsJson(value);

                if (json != null)
                {
                    StructureJsonGenerator.WriteRawValue(json.ToString());
                }
                else
                {
                    StructureJsonGenerator.WriteString(value);
                }
                
                StructureJsonGenerator.WriteEndObject();
            }

            StructureJsonGenerator.WriteEndArray();

            // close meta attribute
            StructureJsonGenerator.WriteEndObject();
        }

        private static JToken ParseMetaAsJson(string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return null;
            }

            try
            {
                return JToken.Parse("{" + content + "}");
            }
            catch
            {
                return null;
            }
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
        protected void WriteComponent(IComponentSuperObject component, int position)
        {
            if (component == null)
            {
                throw new ArgumentNullException("component");
            }

            _log.Debug("{}");
            StructureJsonGenerator.WriteStartObject();
            StructureJsonGenerator.WriteStringField("id", component.Id);

            WriteLocalizedText("name", "names", component.Concept.Names, StructureJsonGenerator, true);

            if (position >= 0)
            {
                StructureJsonGenerator.WriteNumberField("keyPosition", position);
            }

            var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

            StructureJsonGenerator.WriteArrayFieldStart("roles");
            StructureJsonGenerator.WriteString(component.Concept.Id);
            StructureJsonGenerator.WriteEndArray();

            var attribute = component as IAttributeSuperObject;

            if (attribute != null)
            {
                StructureJsonGenerator.WriteObjectFieldStart("relationship");


                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DataSet)
                {
                    StructureJsonGenerator.WriteObjectFieldStart("dataflow");
                    StructureJsonGenerator.WriteEndObject();
                }
                else if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup)
                {
                    StructureJsonGenerator.WriteArrayFieldStart("dimensions");

                    foreach (var dimension in attribute.DimensionReferences)
                    {
                        StructureJsonGenerator.WriteString(dimension);
                    }

                    StructureJsonGenerator.WriteEndArray();
                }
                else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Group)
                {
                    var dsd = attribute.BuiltFrom.IdentifiableParent.IdentifiableParent as IDataStructureObject;

                    if (dsd == null)
                    {
                        throw new ArgumentException($"Missing DSD of attribute {attribute.BuiltFrom.GetFullIdPath(true)}");
                    }
                    var group = dsd.Groups.FirstOrDefault(g => g.Id.Equals(attribute.AttachmentGroup, StringComparison.InvariantCultureIgnoreCase));

                    if (group == null)
                    {
                        throw new ArgumentException($"Missing Group ({attribute.AttachmentGroup}) of attribute {attribute.BuiltFrom.GetFullIdPath(true)}");
                    }

                    StructureJsonGenerator.WriteArrayFieldStart("dimensions");

                    foreach (var dimension in group.DimensionRefs)
                    {
                        StructureJsonGenerator.WriteString(dimension);
                    }

                    StructureJsonGenerator.WriteEndArray();
                }
                else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Observation)
                {
                    StructureJsonGenerator.WriteObjectFieldStart("observation");
                    StructureJsonGenerator.WriteEndObject();
                }

                StructureJsonGenerator.WriteEndObject();
            }

            _log.Debug("[values]");
            StructureJsonGenerator.WriteArrayFieldStart("values");
            var allCodes = new List<string>(GetReportedValues(component.Id));

            var codelist = isTime ? null : component.GetCodelist(true);
            var map = !isTime && _useHierarchicalCodelists
                ? _hclDictionary.ContainsKey(component.Id) ? _hclDictionary[component.Id] : HclSupport.RetrieveCodes(codelist)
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
                StructureJsonGenerator.WriteStartObject();

                if (isTime)
                {
                    var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    StructureJsonGenerator.WriteStringField("start", start);
                    StructureJsonGenerator.WriteStringField("end", end);
                    StructureJsonGenerator.WriteStringField("id", currentCode);
                    WriteLocalizedText("name", "names", currentCode, StructureJsonGenerator);
                }
                else
                {
                    var code = FindCodelistItemByValue(codelist, currentCode);

                    if (code != null)
                    {
                        StructureJsonGenerator.WriteStringField("id", code.Item1.Id);
                        StructureJsonGenerator.WriteNumberField("order", code.Item2);
                        WriteLocalizedText("name", "names", code.Item1.Names, StructureJsonGenerator, true);

                        if (!string.IsNullOrEmpty(code.Item1.ParentCode))
                        {
                            StructureJsonGenerator.WriteStringField("parent", code.Item1.ParentCode);
                        }

                        if (_useHierarchicalCodelists && map!=null)
                        {
                            var parents = map.TryGetValue(currentCode, out var hcl) 
                                ? hcl.Parents 
                                : null;

                            if (parents!=null && parents.Count > 0)
                            {
                                StructureJsonGenerator.WriteArrayFieldStart("parents");
                                foreach (var p in parents)
                                {
                                    StructureJsonGenerator.WriteString(p);
                                }
                                StructureJsonGenerator.WriteEndArray();
                            }
                        }

                        if (ObjectUtil.ValidCollection(code.Item1.Annotations))
                        {
                            StructureJsonGenerator.WriteArrayFieldStart("annotations");
                            WriteAnnotationReferences(code.Item1.Annotations, StructureJsonGenerator);
                            StructureJsonGenerator.WriteEndArray();
                        }
                    }
                    else
                    {
                        if (codelist != null)
                        {
                            StructureJsonGenerator.WriteStringField("id", currentCode);
                            WriteLocalizedText("name", "names", currentCode, StructureJsonGenerator);
                        }
                        else
                        {
                            StructureJsonGenerator.WriteStringField("value", currentCode);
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
                StructureJsonGenerator.WriteEndObject();
            }

            _log.Debug("[/values]");
            StructureJsonGenerator.WriteEndArray();

            // Component annotations

            if (component.HasAnnotations() || component.Concept.HasAnnotations())
            {
                StructureJsonGenerator.WriteArrayFieldStart("annotations");

                if (component.HasAnnotations())
                    WriteAnnotationReferences(component.BuiltFrom.Annotations, StructureJsonGenerator);

                if (component.Concept.HasAnnotations())
                    WriteAnnotationReferences(component.Concept.BuiltFrom.Annotations, StructureJsonGenerator);

                StructureJsonGenerator.WriteEndArray();
            }

            _log.Debug("{/}");
            StructureJsonGenerator.WriteEndObject();
        }

        
        /// <summary>
        /// Writes annotation array at structure/annotations
        /// </summary>
        private void WriteStructureAnnotations()
        {
            StructureJsonGenerator.WriteArrayFieldStart("annotations");

            if (_annotations != null)
            {
                foreach (var annotation in _annotations)
                {
                    WriteAnnotation(annotation);
                }
            }

            StructureJsonGenerator.WriteEndArray();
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
            StructureJsonGenerator.WriteStartObject();

            if (annotation.Id != null)
            {
                StructureJsonGenerator.WriteStringField("id", annotation.Id);
            }

            if (annotation.Title != null)
            {
                StructureJsonGenerator.WriteStringField("title", annotation.Title);
            }

            if (annotation.Type != null)
            {
                StructureJsonGenerator.WriteStringField("type", annotation.Type);
            }

            if (annotation.Uri != null)
            {
                StructureJsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            }

            WriteLocalizedText("text", "texts", annotation.Text, StructureJsonGenerator);

            _log.Debug("{/}");
            StructureJsonGenerator.WriteEndObject();
        }

        #endregion

        /// <summary>
        /// Stores annotation object at the global storage (structure/annotations), and writes index from this storage as a reference
        /// </summary>
        /// <param name="annotations"></param>
        protected void WriteAnnotationReferences(IList<IAnnotation> annotations, JsonGenerator jsonGenerator)
        {
            foreach (var annotation in annotations)
            {
                if (!_annotations.Contains(annotation))
                    _annotations.Add(annotation);

                jsonGenerator.WriteNumber(_annotations.IndexOf(annotation));
            }
        }

        private static IList<IAnnotation> MergeStructureAnnotations(IList<IAnnotation> dataflowAnnotations, IList<IAnnotation> dsdAnnotations)
        {
            if (!ObjectUtil.ValidCollection(dataflowAnnotations))
                return dsdAnnotations;

            if (!ObjectUtil.ValidCollection(dsdAnnotations))
                return dataflowAnnotations;

            var typeHash = new HashSet<string>();
            var result = new List<IAnnotation>();

            foreach (var ann in dataflowAnnotations)
            {
                if (!string.IsNullOrEmpty(ann.Type))
                    typeHash.Add(ann.Type);

                result.Add(ann);
            }

            foreach (var ann in dsdAnnotations)
            {
                if (!string.IsNullOrEmpty(ann.Type) && typeHash.Contains(ann.Type))
                    continue;

                result.Add(ann);
            }

            return result;
        }

        /// <summary>
        /// Write a localized Text
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="textTypeWrapper"></param>
        /// <param name="provideAtLeastOneItem"></param>
        /// <param name="jsonGenerator"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, IList<ITextTypeWrapper> textTypeWrapper, JsonGenerator jsonGenerator, bool provideAtLeastOneItem = false)
        {
            if (textTypeWrapper == null || string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || (textTypeWrapper.Count == 0 && !provideAtLeastOneItem))
            {
                return;
            }

            var translations = Translator.GetSelectedTextInPreferredLanguages(textTypeWrapper, provideAtLeastOneItem);

            if (translations == null || !translations.Any())
            {
                return;
            }

            jsonGenerator.WriteStringField(propertyName, translations[0].Value);


            jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (translations != null)
            {
                foreach (var text in translations)
                {
                    jsonGenerator.WriteStringField(text.Locale, text.Value);
                }
            }

            jsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Write a localized Text
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="texts"></param>
        /// <param name="provideAtLeastOneItem"></param>
        /// <param name="jsonGenerator"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, IDictionary<CultureInfo, string> texts, JsonGenerator jsonGenerator, bool provideAtLeastOneItem = false)
        {
            if (texts == null || string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || (texts.Count == 0 && !provideAtLeastOneItem))
            {
                return;
            }

            var translations = Translator.GetSelectedTextInPreferredLanguages(texts, provideAtLeastOneItem);

            if (translations == null || !translations.Any())
            {
                return;
            }

            jsonGenerator.WriteStringField(propertyName, translations[0].Value);

            jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (translations != null)
            {
                foreach (var translation in translations)
                {
                    jsonGenerator.WriteStringField(translation.Key, translation.Value);
                }
            }

            jsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Write a Text with default language
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="text"></param>
        /// <param name="jsonGenerator"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, string text, JsonGenerator jsonGenerator)
        {
            if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            jsonGenerator.WriteStringField(propertyName, text);
            jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (!string.IsNullOrEmpty(text))
            {
                jsonGenerator.WriteStringField(Translator.DefaultLanguage.Name, text);
            }

            jsonGenerator.WriteEndObject();
        }

        private struct GroupAttributeKey
        {
            /// <summary>
            /// Group key
            /// </summary>
            public string GroupKey { get; set; }
            /// <summary>
            /// Max index of Attribute in this group
            /// </summary>
            public int MaxIndex { get; set; }
            /// <summary>
            /// Index of Attribute in structure / Index of attribute value 
            /// </summary>
            public List<KeyValuePair<int, int>> Attributes { get; set; }
            public IList<IAnnotation> Annotations { get; set; }
        }

        /// <summary>
        /// Writes the closing tags (only if needed) for the
        /// - observations object in the current series object
        /// - current series object
        /// - series object in the current dataSet object
        /// - current dataSet object
        /// - dataSets array
        /// along with the structure.
        /// </summary>
        /// <param name="footer">
        /// The footer.
        /// </param>
        public override void Close(params IFooterMessage[] footer)
        {
            base.Close(footer);

            try
            {
                CloseDataSet(true);

                JsonGenerator.WriteEnd(); // Closes dataSets array

                WriteStructures();

                // close JSON document
                JsonGenerator.WriteEndObject();

                WriteErrors();
            }
            catch (IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                JsonGenerator.Close();
            }
        }


        /// <summary>
        /// Sets Msd related to current DSD
        /// </summary>
        /// <param name="msd"></param>
        protected override void SetCurrentMsd(IMetadataStructureDefinitionObject msd)
        {
            base.SetCurrentMsd(msd);

            _metadataAttributes = new Dictionary<string, KeyValuePair<IMetadataAttributeObject, IConceptObject>>();

            var conceptSchemes = new Dictionary<string, IConceptSchemeObject>();

            foreach (var metadataAttribute in msd.MetadataAttributes)
            {
                var metaAttributeId = metadataAttribute.GetFullIdPath(false);

                if (!conceptSchemes.TryGetValue(metadataAttribute.ConceptRef.MaintainableUrn.AbsoluteUri, out var conceptScheme))
                {
                    conceptScheme = (IConceptSchemeObject) ObjectRetrievalManager.GetMaintainableObject(metadataAttribute.ConceptRef);
                    conceptSchemes.Add(metadataAttribute.ConceptRef.MaintainableUrn.AbsoluteUri, conceptScheme);
                }

                var meta = new KeyValuePair<IMetadataAttributeObject, IConceptObject>(
                    metadataAttribute, 
                    conceptScheme.GetItemById(metadataAttribute.ConceptRef.FullId)
                );

                codesForComponentMap.Add(metaAttributeId, new List<string>());
                _metadataAttributes.Add(metaAttributeId, meta);
            }
        }

        /// <summary>
        /// Writes errors array.
        /// </summary>
        private void WriteErrors()
        {
            _log.Debug("{errors}");

            JsonGenerator.WriteArrayFieldStart("errors");

            if (_errors != null)
            {
                foreach (var errorMessage in _errors)
                {
                    WriteError(errorMessage);
                }
            }

            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Write error.
        /// </summary>
        /// <param name="footerMessage">The error.</param>
        private void WriteError(IFooterMessage footerMessage)
        {
            _log.Debug("{error}");
            JsonGenerator.WriteStartObject();

            if (footerMessage.Code != null)
            {
                JsonGenerator.WriteStringField("code", footerMessage.Code);
            }

            WriteLocalizedText("title", "titles", footerMessage.FooterText, JsonGenerator);

            _log.Debug("{/error}");
            JsonGenerator.WriteEndObject();
        }

        #region Hierarchical Codelist support through dataflow/dsd annotations

        private void BindHierarchicalCodelists(IDataflowObject dataflow, IDataStructureObject dsd)
        {
            if (_useHierarchicalCodelists)
            {
                var lang = Translator.SelectedLanguage;

                _hclDictionary = HclSupport.RetrieveHclCodes(
                    dataflow, 
                    dsd, 
                    ObjectRetrievalManager, 
                    lang?.TwoLetterISOLanguageName
                );
            }
        }

        #endregion

        protected void WriteMeasureValue(IObservation obs, string id)
        {
            // Try to get attribute from Observation, fall back to SeriesKey
            IKeyValue kv = obs.GetAttribute(id) ?? obs.SeriesKey.GetAttribute(id);

            //Code is for simple values and we also need to check for multiple values
            string attrValue = kv?.Code;
            List<IComplexNodeValue> complexNodeValues = kv?.ComplexNodeValues;

            if (attrValue != null)
            {
                JsonGenerator.WriteRawValue(attrValue);
            }
            else if (complexNodeValues != null && complexNodeValues.Count > 0)
            {
                // Write array values
                JsonWriterUtil.WriteStringArray(JsonGenerator, null, complexNodeValues.Select(cnv => cnv.Code).ToList());
            }
            else
            {
                JsonGenerator.WriteNull();
            }
        }

    }
}