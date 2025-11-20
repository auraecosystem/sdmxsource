using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Util.Objects.Annotation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Model;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Sdmx.Util.Objects;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    /// <summary>
    /// This class is responsible for writing SDMX-Csv v2.0 data messages.
    /// https://github.com/sdmx-twg/sdmx-csv/blob/master/data-message/docs/sdmx-csv-field-guide.md
    /// </summary>
    public class CsvV20DataWriterEngine : CsvDataWriterEngineBase
    {
        private IDataflowObject _currentDataflow;
        private DatasetAction _currentAction;
        private string _currentDataflowName;
        private string _lastDimension;

        private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;
        private IMetadataStructureDefinitionObject _currentMsdObject;
        private const string STRUCTURE_COLUMN_ID = "STRUCTURE";
        private const string STRUCTURE_ID_COLUMN_ID = "STRUCTURE_ID";
        private const string STRUCTURE_NAME_COLUMN_ID = "STRUCTURE_NAME";
        private const string STRUCTURE_COLUMN_VALUE = "DATAFLOW";
        private const string VALUE_COLUMN_ID = "OBS_VALUE";
        private const string ACTION_COLUMN_ID = "ACTION";

        private const string VALID_FROM = "VALID_FROM";
        private const string VALID_TO = "VALID_TO";


        private readonly List<string> _requestedComponentIds;
        private List<string> _metadataAttributes;
        private readonly Dictionary<string, IConceptSchemeObject> _metaConceptSchemes;
        private readonly bool _includeHistory;
        private readonly bool _isLabelOutput;
        private string _currentValidFrom;
        private string _currentValidTo;

        /// <summary>
        /// 
        /// </summary>
        public CsvV20DataWriterEngine(Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, SdmxCsvOptions options, ITranslator translator, ISdmxObjectRetrievalManager objectRetrievalManager)
        :base(outStream, superObjectRetrievalManager, options, translator)
        {
            _requestedComponentIds = options.RequestedComponentIds ?? new List<string>();
            _objectRetrievalManager = objectRetrievalManager;
            _metadataAttributes = new List<string>();
            _metaConceptSchemes = new Dictionary<string, IConceptSchemeObject>();
            _includeHistory = options.IncludeHistory;
            _isLabelOutput = options.CsvLabels.Equals(CsvLabels.GetFromEnum(CsvLabelsEnumType.Name));
        }

        /// <summary>
        /// Starts the dataset. Writes the header
        /// </summary>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="dataStructure">
        /// The data structure.
        /// </param>
        /// <param name="header">
        /// The header.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartDataset(IDataflowObject dataflow, IDataStructureObject dataStructure, IDatasetHeader header, params IAnnotation[] annotations)
        {
            CheckClosed();

            if (dataflow == null)
                throw new ArgumentNullException("dataflow");

            if (dataStructure == null)
                throw new ArgumentNullException("dataStructure");

            // The same dataflow, different action (updated-after case)
            if (datasetStarted && _currentDataflow.Urn == dataflow.Urn)
            {
                FlushRow();
                ResetDatasetBuffer();
                ResetSeriesKey();
                ResetGroupBuffer();
                ResetObsBuffer();
                currentPosition = DataPosition.Dataset;
                _currentAction = header?.Action ?? DatasetAction.GetFromEnum(DatasetActionEnumType.Information);

                SetCurrentIncludeHistoryValues(header);
                return;
            }

            _currentAction = header?.Action ?? DatasetAction.GetFromEnum(DatasetActionEnumType.Information);
            _currentDataflow = dataflow;

            if (header != null && header.DataStructureReference != null)
            {
                dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(dimensionAtObservation))
            {
                dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }

            currentDsdSuperObject = superObjectRetrievalManager.GetDataStructureSuperObject(dataStructure.AsReference.MaintainableReference);

            SetCurrentMsd(dataStructure);

            SetCurrentIncludeHistoryValues(header);
            WriteCsvHeader(dataflow, dataStructure);
            datasetStarted = true;
        }


        /// <summary>
        /// Writes the attribute value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public override void WriteAttributeValue(string id, string valueRen)
        {
            WriteScalarValue(id, valueRen,true);
        }

        protected override void WriteScalarValue(string id, string valueRen, bool isAttribute)
        {
            CheckClosed();
            CheckDatasetStarted();

            if (currentPosition == DataPosition.Group)
            {
                var attributeKeyValue = new KeyValuePair<string, string>(id, valueRen);

                //Is MsdAttribute
                if (_metadataAttributes.Any(c => c.Equals(id, StringComparison.CurrentCultureIgnoreCase)))
                {
                    _currentMsdAttributes.Add(attributeKeyValue);
                }
                else
                {
                    if (_groupValues.TryGetValue(_currentGroupKey, out var currentGroupValues))
                    {
                        currentGroupValues.Add(attributeKeyValue);                        
                    }
                    else
                    {
                        _groupValues.Add(_currentGroupKey, new List<KeyValuePair<string, string>>() { attributeKeyValue });
                    }
                }

                return;
            }

            if (currentPosition == DataPosition.SeriesKey)
            {
                currentPosition = DataPosition.SeriesKeyAttribute;
            }

            var arr = GetPositionalArray();
            var column = Validate(id, isAttribute);
            
            arr[column.Index] = GetValue(valueRen, column);

            if (_isLabelOutput)
            {
                column = Validate(id, isAttribute, true);
                arr[column.Index] = GetValue(valueRen, column, true);
            }

        }

        private Column Validate(string id, bool isAttribute, bool isName = false)
        {
            if (!columnMap.TryGetValue(isAttribute ? GetAttrId(id, isName) : GetMeasureId(id, isName), out var column))
            {
                throw new InvalidOperationException($"Invalid {(isAttribute ? "Attribute" : "Measure")}: " + id);
            }

            return column;
        }

        private string[] GetPositionalArray()
        {
            var arr = seriesBuffer;

            if (currentPosition == DataPosition.Observation)
            {
                arr = currentObsBuffer;
            }
            else if (currentPosition == DataPosition.Dataset)
            {
                arr = datasetBuffer;
            }

            return arr;
        }


        public override void WriteComplexAttributeValue(IKeyValue keyValue)
        {
            WriteArrayValues(keyValue, true);
        }

        public void WriteArrayValues(IKeyValue keyValue,bool isAttribute)
        {
            CheckClosed();
            CheckDatasetStarted();

            //build the string value
            StringBuilder sb = new StringBuilder();
            if (keyValue.ComplexNodeValues != null && keyValue.ComplexNodeValues.Count > 0)
            {
                int countNodes = 0;
                foreach (ComplexNodeValue node in keyValue.ComplexNodeValues.Cast<ComplexNodeValue>())
                {
                    if (node.Code != null)
                    {
                        if (countNodes > 0)
                        {
                            //the value used in java is csvOutputConfig.getSubFieldSeparationChar() that defaults to ;
                            sb.Append(GetSubFieldDelimiter());
                        }

                        //in java csvOutputConfig.isInternalSdmxCsv() || csvOutputConfig.getEscapeValues() == EscapeCsvValues.ESCAPE_ALL ? "\"" + node.getCode() + "\"" : node.getCode()

                        sb.Append(node.Code);
                        countNodes++;
                    }
                    else if (node.TextValues != null && node.TextValues.Count > 0)
                    {
                        foreach (var text in node.TextValues)
                        {
                            if (countNodes > 0)
                            {
                                sb.Append(";");
                            }

                            //in java
                            //if (csvOutputConfig.isInternalSdmxCsv() || csvOutputConfig.getEscapeValues() == EscapeCsvValues.ESCAPE_ALL)
                            //{
                            //    sb.append("\"").append(text.getLocale() != null ? text.getLocale() + ":" + text.getValue() : text.getValue()).append("\"");
                            //}
                            //else
                            sb.Append(text.Locale != null ? text.Locale + ":" + text.Value : text.Value);
                            countNodes++;
                        }
                    }
                }
            }

            var arr = GetPositionalArray();
            var column = Validate(keyValue.Concept, isAttribute);
            
            arr[column.Index] = sb.ToString();

            if (_isLabelOutput)
            {
                column = Validate(keyValue.Concept, isAttribute, true);
                arr[column.Index] = sb.ToString();
            }
        }
        public override void WriteComplexMeasureValue(IKeyValue keyValue)
        {
            WriteArrayValues(keyValue,false);
        }

        /// <summary>
        /// Start a group.
        /// </summary>
        /// <param name="groupId">
        /// The group id.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            CheckClosed();
            CheckDatasetStarted();
            FlushRow();

            flushObsRequired = true;
            ResetSeriesKey();
            ResetGroupBuffer();
            _currentGroupKey = new Dictionary<string, string>();
            _currentMsdAttributes = new List<KeyValuePair<string, string>>();
            currentPosition = DataPosition.Group;
        }

        public override void WriteObservation(string obsConceptValue, params IAnnotation[] annotations)
        {
            CheckClosed();
            CheckDatasetStarted();
            FlushRow();

            currentPosition = DataPosition.Observation;
            ResetObsBuffer();

            currentObsBuffer[0] = STRUCTURE_COLUMN_VALUE;
            currentObsBuffer[1] = UrnUtil.GetUrnPostfix(_currentDataflow.AgencyId, _currentDataflow.Id, _currentDataflow.Version);

            if (_isLabelOutput)
            {
                // STRUCTURE NAME
                currentObsBuffer[2] = _currentDataflowName;
                currentObsBuffer[3] = _currentAction.ShortFormat;
            }
            else
            {
                currentObsBuffer[2] = _currentAction.ShortFormat;
            }

            //Time Dimension or Dimension at observation (if time dimension is missing)
            if (_requestedComponentIds.Any(c => c.Equals(_lastDimension, StringComparison.CurrentCultureIgnoreCase)))
            {
                Column column;
                if (!columnMap.TryGetValue(GetDimId(_lastDimension), out column))
                    throw new InvalidOperationException("Invalid Dimension: " + _lastDimension);

                currentObsBuffer[column.Index] = NormalizeTimeFormat(column, obsConceptValue);

                if (!column.IsTimeDimension && !string.IsNullOrEmpty(obsConceptValue) && _isLabelOutput)
                {
                    if (!columnMap.TryGetValue(GetDimId(_lastDimension, true), out column))
                    {
                        throw new InvalidOperationException("Invalid Dimension: " + _lastDimension);
                    }

                    currentObsBuffer[column.Index] = GetValue(obsConceptValue, column, true);
                }
            }

            GenerateGroupBuffer(obsConceptValue);
            flushObsRequired = true;

        }
        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="observationConceptId">
        /// The observation concept id.
        /// </param>
        /// <param name="obsConceptValue">
        /// The observation concept value.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (currentDsdSuperObject.Measures.Count != 1 || !currentDsdSuperObject.Measures.Any(m => m.Id.Equals(PrimaryMeasure.FixedId, StringComparison.Ordinal)))
            {
                throw new SdmxSyntaxException("SDMX 2.1 method called with a datastructure with multiple measures in a SDMX 3.0.0 compliant format");
            }

            // we cannot change the observation concept id
            WriteObservation(obsConceptValue, annotations);
            WriteMeasureValue(PrimaryMeasure.FixedId, obsValue);
        }


        protected override void GenerateGroupBuffer(string timeValue)
        {
            if (_currentGroupKey.ContainsKey(DimensionObject.TimeDimensionFixedId) && !string.IsNullOrEmpty(timeValue))
            {
                _currentGroupKey[DimensionObject.TimeDimensionFixedId] = timeValue;
            }

            var attributeValues = new List<KeyValuePair<string, string>>();

            //DSD attributes
            var keyValueAttributes = _groupValues.Where(x => x.Key.Similar(_currentGroupKey))
                .SelectMany(x => x.Value);
            attributeValues.AddRange(keyValueAttributes);

            //MSD attributes
            attributeValues.AddRange(_currentMsdAttributes);

            groupBuffer[0] = STRUCTURE_COLUMN_VALUE;
            groupBuffer[1] = UrnUtil.GetUrnPostfix(_currentDataflow.AgencyId, _currentDataflow.Id, _currentDataflow.Version);

            if (_isLabelOutput)
            {
                // STRUCTURE NAME
                groupBuffer[2] = _currentDataflowName;
                groupBuffer[3] = _currentAction.ShortFormat;
            }
            else
            {
                groupBuffer[2] = _currentAction.ShortFormat;
            }

            foreach (var groupKeyVal in _currentGroupKey)
            {
                if (!columnMap.TryGetValue(GetDimId(groupKeyVal.Key), out var column))
                {
                    throw new InvalidOperationException("Invalid Dimension: " + groupKeyVal.Key);
                }

                groupBuffer[column.Index] = GetValue(groupKeyVal.Value, column);

                if (_isLabelOutput)
                {
                    if (!columnMap.TryGetValue(GetDimId(groupKeyVal.Key, true), out column))
                    {
                        throw new InvalidOperationException("Invalid Attribute: " + groupKeyVal.Key);
                    }

                    groupBuffer[column.Index] = GetValue(groupKeyVal.Value, column, true);
                }
            }

            foreach (var value in attributeValues)
            {
                if (!columnMap.TryGetValue(GetAttrId(value.Key), out var column))
                {
                    throw new InvalidOperationException("Invalid Attribute: " + value.Key);
                }

                groupBuffer[column.Index] = GetValue(value.Value, column);

                if (_isLabelOutput)
                {
                    if (!columnMap.TryGetValue(GetAttrId(value.Key, true), out column))
                    {
                        throw new InvalidOperationException("Invalid Attribute: " + value.Key);
                    }

                    groupBuffer[column.Index] = GetValue(value.Value, column, true);
                }
            }

            if (_includeHistory)
            {
                if (!columnMap.TryGetValue(VALID_FROM, out var columnValidFrom))
                {
                    throw new InvalidOperationException("Invalid column: " + VALID_FROM);
                }

                groupBuffer[columnValidFrom.Index] = _currentValidFrom;

                if (!columnMap.TryGetValue(VALID_TO, out var columnValidTo))
                {
                    throw new InvalidOperationException("Invalid column: " + VALID_TO);
                }

                groupBuffer[columnValidTo.Index] = _currentValidTo;
            }
        }

        protected override void FlushRow()
        {
            if (!flushObsRequired)
                return;

            flushObsRequired = false;

            GenerateGroupBuffer(string.Empty);

            for (var i = 0; i < currentObsBuffer.Length; i++)
            {
                csvWriter.WriteField(currentObsBuffer[i] ?? seriesBuffer[i] ?? datasetBuffer[i] ?? groupBuffer[i]);
            }

            csvWriter.NextRecord();
        }
        #region Private methods

        /// <summary>
        /// Initialize the CSV header for SDMX-CSV v2.0
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dataStructure"></param>
        /// 
        protected override void WriteCsvHeader(IDataflowObject dataflow, IDataStructureObject dataStructure)
        {
            base.columnMap = new Dictionary<string, Column>();
            var index = 0;

            // STRUCTURE
            // Add the subfield separator if the DSD has at least
            // one attribute/measure with complex representation
            if (HasComplexComponents(dataStructure))
            {
                base.csvWriter.WriteField($"{STRUCTURE_COLUMN_ID}[{GetSubFieldDelimiter()}]");
            }
            else
            {
                base.csvWriter.WriteField(STRUCTURE_COLUMN_ID);
            }
            index++;

            // STRUCTURE ID
            csvWriter.WriteField(STRUCTURE_ID_COLUMN_ID);
            index++;

            if (_isLabelOutput)
            {
                // STRUCTURE NAME
                csvWriter.WriteField(STRUCTURE_NAME_COLUMN_ID);
                index++;

                _currentDataflowName = _translator.GetTranslation(_currentDataflow.Names);
            }

            // ACTION
            csvWriter.WriteField(ACTION_COLUMN_ID);
            index++;

            // Requested Dimensions
            if (dataStructure?.DimensionList?.Dimensions != null)
            {
                foreach (var dim in dataStructure.DimensionList.Dimensions)
                {
                    if (_requestedComponentIds.Any(r => r.Equals(dim.Id, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        columnMap[GetDimId(dim.Id)] = new Column(dim.Id, index++, dim.TimeDimension, false);
                        csvWriter.WriteField(GetColumn(dim.Id, dim));

                        _lastDimension = dim.Id;

                        if (_isLabelOutput)
                        {
                            columnMap[GetDimId(dim.Id, true)] = new Column(dim.Id, index++, dim.TimeDimension, false);
                            csvWriter.WriteField(GetColumn(dim.Id, dim, true));
                        }
                    }
                }
            }

            // Requested Measures
            // For sdmx version < 3.0 primary measure and measures are the same, please check the constructor
            // for MeasureListCore
            if (dataStructure?.MeasureList?.Measures != null)
            {
                foreach (var measure in dataStructure.MeasureList.Measures)
                {
                    if (_requestedComponentIds.Any(r => r.Equals(measure.Id, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        columnMap[GetMeasureId(measure.Id)] = new Column(measure.Id, index++, false, measure.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                        
                        if (IsComplex(measure))
                        {
                            csvWriter.WriteField($"{GetColumn(measure.Id, measure)}[]");
                        }
                        else
                        {
                            csvWriter.WriteField(GetColumn(measure.Id, measure));
                        }

                        if (_isLabelOutput)
                        {
                            columnMap[GetMeasureId(measure.Id, true)] = new Column(measure.Id, index++, false, measure.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                            csvWriter.WriteField(GetColumn(measure.Id, measure, true));
                        }
                    }
                }
            }

            // Requested Attributes 
            var hasAttributes = false;

            if (dataStructure?.AttributeList?.Attributes != null)
            {
                foreach (var attr in dataStructure.AttributeList.Attributes)
                {
                    if (_requestedComponentIds.Any(r => r.Equals(attr.Id, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        columnMap[GetAttrId(attr.Id)] = new Column(attr.Id, index++, false, attr.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                        if (IsComplex(attr))
                        {
                            csvWriter.WriteField($"{GetColumn(attr.Id, attr)}[]");
                        }
                        else
                        {
                            csvWriter.WriteField(GetColumn(attr.Id, attr));
                        }

                        if (_isLabelOutput)
                        {
                            columnMap[GetAttrId(attr.Id, true)] = new Column(attr.Id, index++, false, attr.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                            csvWriter.WriteField(GetColumn(attr.Id, attr, true));
                        }

                        hasAttributes = true;
                    }
                }
            }

            // Requested metadata attributes 
            if (_currentMsdObject != null)
            {
                _metadataAttributes = new List<string>();
                foreach (var metadataAttribute in _currentMsdObject.MetadataAttributes)
                {
                    var hierarchicalId = metadataAttribute.GetFullIdPath(false);
                    _metadataAttributes.Add(hierarchicalId);
                    if (_requestedComponentIds.Any(r => r.Equals(hierarchicalId, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        // In case measure or attribute is written
                        if (columnMap.ContainsKey(VALUE_COLUMN_ID) || hasAttributes)
                        {
                            throw new SdmxNotImplementedException();
                        }

                        columnMap[GetAttrId(hierarchicalId)] = new Column(hierarchicalId, index++, false, metadataAttribute.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false)
                        {
                            IsMeta = true
                        };

                        csvWriter.WriteField(GetColumn(hierarchicalId, metadataAttribute));

                        if (_isLabelOutput)
                        { 
                            columnMap[GetAttrId(hierarchicalId, true)] = new Column(hierarchicalId, index++, false, metadataAttribute.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false)
                            {
                                IsMeta = true
                            };
                            csvWriter.WriteField(GetColumn(hierarchicalId, metadataAttribute, true));
                        }
                    }
                }
            }

            if (_includeHistory)
            {
                columnMap[VALID_FROM] = new Column(VALID_FROM, index++, false, false);
                csvWriter.WriteField(VALID_FROM);

                columnMap[VALID_TO] = new Column(VALID_TO, index++, false, false);
                csvWriter.WriteField(VALID_TO);
            }

            datasetBuffer = new string[index];
            seriesBuffer = new string[index];
            currentObsBuffer = new string[index];
            groupBuffer = new string[index];
            csvWriter.NextRecord();
        }

        private bool HasComplexComponents(IDataStructureObject dataStructure)
        {
            if (dataStructure.AttributeList != null)
            {
                if (dataStructure.Attributes.Any(a => _requestedComponentIds.Contains(a.Id) && IsComplex(a)))
                {
                    return true;
                }
            }
            
            if (dataStructure.Measures != null)
            {
                if (dataStructure.Measures.Any(a => _requestedComponentIds.Contains(a.Id) && IsComplex(a))) { return true; }
            }

            return false;
        }

        private static bool IsComplex(IComponent attribute)
        {
            if (attribute.IsMultilingual)
            {
                return true;
            }

            if (attribute.Representation != null)
            {
                if (attribute.Representation.MaxOccurs!= null && 
                    ( attribute.RepresentationMaxOccurs.IsUnbounded  
                    || attribute.RepresentationMaxOccurs?.Occurrences > 1 ))
                {
                    return true;
                }

                if (attribute.RepresentationMinOccurs != 1)
                {
                    return true;
                }

                if (attribute.Representation.TextFormat?.TextType?.EnumType == TextEnumType.Xhtml)
                {
                    return true;
                }
            }

            return false;
        }

        private string GetSubFieldDelimiter()
        {
            switch(csvWriter.Configuration.Delimiter)
            {
                case ";":
                    return "|";
                default:
                    return ";";
            }
        }

        private void SetCurrentMsd(IDataStructureObject dsd)
        {
            if (_objectRetrievalManager == null)
            {
                return;
            }

            if (!dsd.Annotations.Any())
            {
                return;
            }

            var msdAnnotation = dsd.Annotations.FirstOrDefault(x => AnnotationConstant.Metadata.Equals(x.Type, StringComparison.OrdinalIgnoreCase));

            if (msdAnnotation == null || string.IsNullOrEmpty(msdAnnotation.Title))
            {
                return;
            }

            var msd = _objectRetrievalManager.GetMaintainableObject<IMetadataStructureDefinitionObject>(new StructureReferenceImpl(msdAnnotation.Title));

            _currentMsdObject = msd ?? throw new SdmxNoResultsException("Can not read dataset, the data set references the MSD '" + msdAnnotation.Title + "' which could not be resolved");
        }

        private string GetColumn(string id, IComponent component, bool isName = false)
        {
            if (_csvOptions.CsvLabels.Equals(CsvLabels.GetFromEnum(CsvLabelsEnumType.Id)) ||
                (_isLabelOutput && !isName))
            {
                return id;
            }

            if (component is IMetadataAttributeObject metaAttribute)
            {
                var conceptScheme = GetMetaAttributeConceptScheme(metaAttribute);
                var concept = conceptScheme.GetItemById(metaAttribute.ConceptRef.FullId);
                return !isName 
                    ? $"{component.Id}: {_translator.GetTranslation(concept.Names)}" 
                    : _translator.GetTranslation(concept.Names);
            }

            var superObj = currentDsdSuperObject.GetComponentById(component.Id);

            return !isName
                ? id + ": " + _translator.GetTranslation(superObj.Concept.Names)
                : _translator.GetTranslation(superObj.Concept.Names);
        }

        private IConceptSchemeObject GetMetaAttributeConceptScheme(IMetadataAttributeObject metadataAttribute)
        {
            var key = metadataAttribute.ConceptRef.MaintainableUrn.AbsoluteUri;

            if (!_metaConceptSchemes.TryGetValue(key, out var conceptScheme))
            {
                conceptScheme = _objectRetrievalManager.GetMaintainableObject<IConceptSchemeObject>(metadataAttribute.ConceptRef);
                _metaConceptSchemes.Add(key, conceptScheme);
            }

            return conceptScheme;
        }

        private void SetCurrentIncludeHistoryValues(IDatasetHeader header)
        {
            if (!_includeHistory || header == null)
            {
                return;
            }

            _currentValidFrom = header.ValidFrom != default ? DateUtil.FormatDate(header.ValidFrom) : null;
            _currentValidTo = header.ValidTo != default ? DateUtil.FormatDate(header.ValidTo) : null;
        }

        #endregion
    }
}
