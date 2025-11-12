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
using System.Linq;
using System.Reflection;
using System.Text;

using log4net;

using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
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
    public abstract class AbstractJsonV10DataWriter : DatasetInfoDataWriterEngine
    {
        /// <summary>
        /// The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly Dictionary<string, Dictionary<string, Tuple<ICode, int>>> _codelistItemOrderMap;
        private readonly List<IAnnotation> _annotations;
        private readonly List<IFooterMessage> _errors;
        private readonly HashSet<string> _missingCodelistCodes;

        /// <summary>
        /// Dictionary used for storing group attribute values provided in non-series keyables
        /// </summary>
        private readonly Dictionary<string, Dictionary<string, Tuple<string, IList<IKeyValue>>>> _groupAttributeValues;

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
        /// Initializes a new instance of the <see cref="AbstractJsonDataWriter"/> class.
        /// </summary>
        /// <param name="jsonGenerator">
        /// The json generator.
        /// </param>
        /// <param name="superObjectRetrievalManager">
        /// The superObjectRetrievalManager.
        /// </param>
        /// <param name="translator">
        /// The translator.
        /// </param>
        protected AbstractJsonV10DataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator) : base(superObjectRetrievalManager)
        {
            _codelistItemOrderMap = new Dictionary<string, Dictionary<string, Tuple<ICode, int>>>();
            _annotations = new List<IAnnotation>();
            _errors = new List<IFooterMessage>();
            _missingCodelistCodes = new HashSet<string>();
            JsonGenerator = jsonGenerator;
            Translator = translator;
            
            _groupAttributeValues = new Dictionary<string, Dictionary<string, Tuple<string, IList<IKeyValue>>>>();

            jsonDatasetHeaderWritten = false;
            jsonDatasetStarted = false;
        }

        /// <summary>
        /// Gets the translator.
        /// </summary>
        public ITranslator Translator { get; private set; }

        /// <summary>
        /// Gets the current key.
        /// </summary>
        protected string CurrentKey { get; private set; }

        /// <summary>
        /// Gets the json generator.
        /// </summary>
        protected JsonGenerator JsonGenerator { get; private set; }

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
                JsonGenerator.WriteObjectFieldStart("data");

                if (!jsonDatasetHeaderWritten)
                {
                    _log.Debug("[dataSets]");
                    JsonGenerator.WriteArrayFieldStart("dataSets");
                }

                jsonDatasetHeaderWritten = true;
            }

            base.StartDataset(dataflow, dsd, header, null);

            // TextFormat is null when representation is enumeration (codelist)
            var measureTextType = CurrentDsdSuperObject.PrimaryMeasure.TextFormat?.TextType.EnumType;

            var nonStringTypes = new[]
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
            };

            isPrimaryMeasureStringType = measureTextType == null || nonStringTypes.All(t => t != measureTextType);

            WriteJsonDataSet(header, MergeStructureAnnotations(dataflow?.Annotations, dsd.Annotations));
        }

        /// <summary>
        /// Closes started series/observations array object.
        /// </summary>
        protected abstract void CloseSeries();

        /// <summary>
        /// Closes last observation written and observations object when series format 
        /// </summary>
        protected abstract void CloseObservations();

        /// <summary>
        /// Writes the attributes.
        /// </summary>
        protected abstract void WriteAttributes();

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
            JsonGenerator.WriteStartObject();
            JsonGenerator.WriteStringField("id", component.Id);

            WriteLocalizedText("name", "names", component.Concept.Names, true);

            if (position >= 0)
            {
                JsonGenerator.WriteNumberField("keyPosition", position);
            }

            var isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);

            JsonGenerator.WriteArrayFieldStart("roles");
            JsonGenerator.WriteString(component.Concept.Id);
            JsonGenerator.WriteEndArray();

            var attribute = component as IAttributeSuperObject;

            if (attribute != null)
            {
                JsonGenerator.WriteObjectFieldStart("relationship");
                

                if (attribute.AttachmentLevel == AttributeAttachmentLevel.DataSet)
                {
                    JsonGenerator.WriteObjectFieldStart("none");
                    JsonGenerator.WriteEndObject();
                }
                else if (attribute.AttachmentLevel == AttributeAttachmentLevel.DimensionGroup)
                {
                    JsonGenerator.WriteArrayFieldStart("dimensions");

                    foreach (var dimension in attribute.DimensionReferences)
                    {
                        JsonGenerator.WriteString(dimension);
                    }

                    JsonGenerator.WriteEndArray();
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

                    JsonGenerator.WriteArrayFieldStart("dimensions");

                    foreach (var dimension in group.DimensionRefs)
                    {
                        JsonGenerator.WriteString(dimension);
                    }

                    JsonGenerator.WriteEndArray();
                }
                else if (attribute.AttachmentLevel == AttributeAttachmentLevel.Observation)
                {
                    JsonGenerator.WriteStringField("primaryMeasure", attribute.PrimaryMeasureReference);
                }

                JsonGenerator.WriteEndObject();
            }

            _log.Debug("[values]");
            JsonGenerator.WriteArrayFieldStart("values");
            var allCodes = GetReportedValues(component.Id);

            foreach (var currentCode in allCodes)
            {
                _log.Debug("{}");
                JsonGenerator.WriteStartObject();
                var id = currentCode;

                if (isTime)
                {
                    var start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    var end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    JsonGenerator.WriteStringField("start", start);
                    JsonGenerator.WriteStringField("end", end);
                    JsonGenerator.WriteStringField("id", id);
                    WriteLocalizedText("name", "names", currentCode);
                }
                else
                {
                    var codelist = component.GetCodelist(true);
                    var code = FindCodelistItemByValue(codelist, currentCode);

                    if (code != null)
                    {
                        JsonGenerator.WriteStringField("id", code.Item1.Id);
                        JsonGenerator.WriteNumberField("order", code.Item2);
                        WriteLocalizedText("name", "names", code.Item1.Names, true);

                        if (!string.IsNullOrEmpty(code.Item1.ParentCode))
                        {
                            JsonGenerator.WriteStringField("parent", code.Item1.ParentCode);
                        }

                        if (ObjectUtil.ValidCollection(code.Item1.Annotations))
                        {
                            JsonGenerator.WriteArrayFieldStart("annotations");
                            WriteAnnotationReferences(code.Item1.Annotations);
                            JsonGenerator.WriteEndArray();
                        }
                    }
                    else
                    {
                        JsonGenerator.WriteStringField("id", currentCode);
                        WriteLocalizedText("name", "names", currentCode);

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
                JsonGenerator.WriteEndObject();
            }

            _log.Debug("[/values]");
            JsonGenerator.WriteEndArray();

            // Component annotations

            if (component.HasAnnotations() || component.Concept.HasAnnotations())
            {
                JsonGenerator.WriteArrayFieldStart("annotations");

                if(component.HasAnnotations())
                    WriteAnnotationReferences(component.BuiltFrom.Annotations);

                if (component.Concept.HasAnnotations())
                    WriteAnnotationReferences(component.Concept.BuiltFrom.Annotations);

                JsonGenerator.WriteEndArray();
            }

            _log.Debug("{/}");
            JsonGenerator.WriteEndObject();
        }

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
                foreach (var groupAttr in key.Attributes)
                {
                    StoreGroupAttribute(groupAttr, key.Key);
                }

                return;
            }

            base.WriteKey(key);

            var sb = new StringBuilder();
            var delimiter = string.Empty;

            foreach (var kv in key.Key.OrderBy(x=>_dimensionOrder[x.Concept]))
            {
                var currentIndex = GetReportedIndex(kv.Concept, kv.Code);
                sb.Append(delimiter + currentIndex);
                delimiter = ":";
            }

            if (CurrentKey != null)
            {
                PrevKey = CurrentKey;
            }

            CurrentKey = sb.ToString();
        }

        /// <summary>
        /// Stores a (group-attached) attribute value with its coordinate
        /// </summary>
        /// <param name="attribute">The IKeyValue instance representing the component id and the value of the attribute</param>
        /// <param name="key">Key of the attribute</param>
        protected void StoreGroupAttribute(IKeyValue attribute, IList<IKeyValue> key)
        {
            if (!_groupAttributeValues.TryGetValue(attribute.Concept, out var attributeValues))
            {
                attributeValues = new Dictionary<string, Tuple<string, IList<IKeyValue>>>();
                
                _groupAttributeValues.Add(attribute.Concept, attributeValues);
            }

            var attributeKeyStr = string.Join(":", key.Select(k => k.Code));

            attributeValues[attributeKeyStr] = new Tuple<string, IList<IKeyValue>>(attribute.Code, key);
        }

        /// <summary>
        /// Retrieves a (group-attached) attribute value belonging to a series key
        /// </summary>
        /// <param name="attributeConcept">The component id of the attribute</param>
        /// <param name="seriesKey">The series key</param>
        /// <param name="obsTime">The obs time</param>
        /// <returns></returns>
        protected string GetGroupAttributeValue(string attributeConcept, IList<IKeyValue> seriesKey, string obsTime, bool isFlat)
        {
            if (!_groupAttributeValues.TryGetValue(attributeConcept, out var attributeValuesDict))
            {
                return null;
            }

            foreach (var (attributeValue, attributeKey) in attributeValuesDict.Values)
            {
                var seriesKeyCount = 0;
                foreach (var sk in seriesKey)
                {
                    foreach (var ak in attributeKey)
                    {
                        if (ak.Concept.Equals(sk.Concept))
                        {
                            if (ak.Concept.Equals(DimensionObject.TimeDimensionFixedId))
                            {
                                if (ak.Code.Equals(obsTime))
                                {
                                    seriesKeyCount++;
                                    break;
                                }
                            }
                            else
                            {
                                if (ak.Code.Equals(sk.Code))
                                {
                                    seriesKeyCount++;
                                    break;
                                }
                            }
                        }
                    }
                }

                if (attributeKey.Count == seriesKeyCount)
                {
                    return attributeValue;
                }

                if (isFlat)
                {
                    var timePeriodKeyValue = attributeKey.FirstOrDefault(x => x.Concept.Equals(DimensionObject.TimeDimensionFixedId));

                    if (timePeriodKeyValue == null)
                    {
                        continue;
                    }

                    if (attributeKey.Count - 1 == seriesKeyCount && timePeriodKeyValue.Code.Equals(obsTime, StringComparison.OrdinalIgnoreCase))
                    {
                        return attributeValue;
                    }
                }

            }

            return null;
        }

        /// <summary>
        /// Writes the structure.
        /// </summary>
        protected void WriteStructure()
        {
            _log.Debug("{structure}");
            JsonGenerator.WriteObjectFieldStart("structure");

            var maint = Dataflow ?? (IMaintainableObject)CurrentDsdSuperObject.BuiltFrom;

            WriteLocalizedText("name", "names", maint.Names, true);
            WriteLocalizedText("description", "descriptions", maint.Descriptions);

            WriteStructureDimensions();
            WriteAttributes();
            WriteAnnotations();

            _log.Debug("{/structure}");
            JsonGenerator.WriteEndObject();

            JsonGenerator.WriteEndObject(); //NB: Assuming that WriteStructure is the last method call in Close method
        }

        /// <summary>
        /// Write a localized Text
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="textTypeWrapper"></param>
        /// <param name="provideAtLeastOneItem"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, IList<ITextTypeWrapper> textTypeWrapper, bool provideAtLeastOneItem = false)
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

            JsonGenerator.WriteStringField(propertyName, translations.First().Value);

            JsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (translations != null)
            {
                foreach (var text in translations)
                {
                    JsonGenerator.WriteStringField(text.Locale, text.Value);
                }
            }

            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Write a localized Text
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="texts"></param>
        /// <param name="provideAtLeastOneItem"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, IDictionary<CultureInfo, string> texts, bool provideAtLeastOneItem = false)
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

            JsonGenerator.WriteStringField(propertyName, translations.First().Value);

            JsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (translations != null)
            {
                foreach (var translation in translations)
                {
                    JsonGenerator.WriteStringField(translation.Key, translation.Value);
                }
            }

            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Write a Text with default language
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="arrayPropertyName"></param>
        /// <param name="text"></param>
        public void WriteLocalizedText(string propertyName, string arrayPropertyName, string text)
        {
            if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            JsonGenerator.WriteStringField(propertyName, text);

            JsonGenerator.WriteObjectFieldStart(arrayPropertyName);

            if (!string.IsNullOrEmpty(text))
            {
                JsonGenerator.WriteStringField(Translator.DefaultLanguage.Name, text);
            }

            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the structure.
        /// </summary>
        protected void WriteStructureDimensions()
        {
            _log.Debug("{dimensions}");
            JsonGenerator.WriteObjectFieldStart("dimensions");

            WriteDimensionsDataset();
            WriteDimensionsSeries();
            WriteDimensionsObservation();

            _log.Debug("{/dimensions}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Stores annotation object at the global storage (structure/annotations), and writes index from this storage as a reference
        /// </summary>
        /// <param name="annotations"></param>
        protected void WriteAnnotationReferences(IList<IAnnotation> annotations)
        {
            foreach (var annotation in annotations)
            {
                if (!_annotations.Contains(annotation))
                    _annotations.Add(annotation);

                var idx = _annotations.IndexOf(annotation);
                JsonGenerator.WriteNumber(idx);
            }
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
            JsonGenerator.WriteStartObject();

            if (annotation.Id != null)
            {
                JsonGenerator.WriteStringField("id", annotation.Id);
            }

            if (annotation.Title != null)
            {
                JsonGenerator.WriteStringField("title", annotation.Title);
            }

            if (annotation.Type != null)
            {
                JsonGenerator.WriteStringField("type", annotation.Type);
            }

            if (annotation.Uri != null)
            {
                JsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            }

            WriteLocalizedText("text", "texts", annotation.Text);

            _log.Debug("{/}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes annotation array at structure/annotations
        /// </summary>
        private void WriteAnnotations()
        {
            JsonGenerator.WriteArrayFieldStart("annotations");

            if (_annotations != null)
            {
                foreach (var annotation in _annotations)
                {
                    WriteAnnotation(annotation);
                }
            }

            JsonGenerator.WriteEndArray();
        }

        protected override void CloseDataSet(bool force)
        {
            if (!jsonDatasetStarted)
            {
                return;
            }

            CloseSeries();

            // Close previous Dataset JSON object
            JsonGenerator.WriteEnd();

            PrevKey = null;
            CurrentKey = null;

            jsonDatasetStarted = false;
        }

        private void WriteJsonDataSet(IDatasetHeader datasetHeader, IList<IAnnotation> annotations)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject();

            jsonDatasetStarted = true;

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
                WriteAnnotationReferences(annotations);
                _log.Debug("[/annotations]");
                JsonGenerator.WriteEndArray();
            }
        }

        private IList<IAnnotation> MergeStructureAnnotations(IList<IAnnotation> dataflowAnnotations, IList<IAnnotation> dsdAnnotations)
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
                if(!string.IsNullOrEmpty(ann.Type) && typeHash.Contains(ann.Type))
                    continue;

                result.Add(ann);
            }

            return result;
        }

        /// <summary>
        /// Writes errors array.
        /// </summary>
        protected void WriteErrors()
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

            WriteLocalizedText("title", "titles", footerMessage.FooterText);

            _log.Debug("{/error}");
            JsonGenerator.WriteEndObject();
        }
    }
}