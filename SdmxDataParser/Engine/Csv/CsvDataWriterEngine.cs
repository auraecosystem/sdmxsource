using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.DataParser.Model;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Sdmx.Util.Objects;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    /// <summary>
    /// This class is responsible for writing SDMX-Csv data messages.
    /// https://github.com/sdmx-twg/sdmx-csv/blob/develop/data-message/docs/sdmx-csv-field-guide.md
    /// </summary>
    public class CsvDataWriterEngine : CsvDataWriterEngineBase
    {
        private const string DATAFLOW_COLUMN_ID = "DATAFLOW";
        private const string VALUE_COLUMN_ID = "OBS_VALUE";

        /// <summary>
        /// 
        /// </summary>
        public CsvDataWriterEngine(Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, SdmxCsvOptions options, ITranslator translator)
            : base(outStream, superObjectRetrievalManager, options, translator)
        {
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
            CheckClosed();
            CheckDatasetStarted();

            if (currentPosition == DataPosition.Group)
            {
                var attributeKeyValue = new KeyValuePair<string, string>(id, valueRen);
                if (_groupValues.TryGetValue(_currentGroupKey, out var currentGroupValues))
                {
                    currentGroupValues.Add(attributeKeyValue);
                }
                else
                {
                    _groupValues.Add(_currentGroupKey, new List<KeyValuePair<string, string>>(){
                        attributeKeyValue });
                }
                return;
            }
            if (currentPosition == DataPosition.SeriesKey)
            {
                currentPosition = DataPosition.SeriesKeyAttribute;
            }

            Column column;

            if (!columnMap.TryGetValue(GetAttrId(id), out column))
                throw new InvalidOperationException("Invalid Attribute: " + id);

            var arr = seriesBuffer;

            if (currentPosition == DataPosition.Observation)
            {
                arr = currentObsBuffer;
            }
            else if (currentPosition == DataPosition.Dataset)
            {
                arr = datasetBuffer;
            }

            arr[column.Index] = GetValue(valueRen, column);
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
            _currentGroupKey = new Dictionary<string, string>();
            currentPosition = DataPosition.Group;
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

            if (datasetStarted)
                throw new InvalidOperationException("Dataset has been already started");

            if (header != null && header.DataStructureReference != null)
            {
                dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(dimensionAtObservation))
            {
                dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }

            currentDsdSuperObject = superObjectRetrievalManager.GetDataStructureSuperObject(dataStructure.AsReference.MaintainableReference);

            WriteCsvHeader(dataflow, dataStructure);
            datasetStarted = true;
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
            CheckClosed();
            CheckDatasetStarted();
            FlushRow();

            if (!columnMap.TryGetValue(GetDimId(observationConceptId), out var column))
            {
                throw new InvalidOperationException("Invalid Dimension: " + observationConceptId);
            }

            currentPosition = DataPosition.Observation;
            currentObsBuffer = new string[currentObsBuffer.Length];
            currentObsBuffer[column.Index] = NormalizeTimeFormat(column, obsConceptValue);

            if(columnMap.TryGetValue(VALUE_COLUMN_ID,out var measureColumn))
            {
                obsValue = GetCultureSpecificValue(obsValue, measureColumn);

                currentObsBuffer[measureColumn.Index] = obsValue;
            }
            
            GenerateGroupBuffer(obsConceptValue);
            flushObsRequired = true;
        }

        protected override void GenerateGroupBuffer(string timeValue)
        {
            if (_currentGroupKey.ContainsKey(DimensionObject.TimeDimensionFixedId))
            {
                _currentGroupKey[DimensionObject.TimeDimensionFixedId] = timeValue;
            }

            var relevantKeys = _groupValues.Keys.Where(x => x.Similar(_currentGroupKey)).ToList();
            var attributeValues = new List<KeyValuePair<string, string>>();
            foreach (var key in relevantKeys)
            {
                attributeValues.AddRange(_groupValues[key]);
            }


            if (attributeValues != null)
            {
                foreach (var value in attributeValues)
                {
                    Column column;
                    if (!columnMap.TryGetValue(GetAttrId(value.Key), out column))
                        throw new InvalidOperationException("Invalid Attribute: " + value.Key);
                    groupBuffer[column.Index] = GetValue(value.Value, column);
                }
            }
        }

        protected override void FlushRow()
        {
            if (!flushObsRequired)
                return;

            flushObsRequired = false;

            for (var i = 0; i < currentObsBuffer.Length; i++)
            {
                csvWriter.WriteField(currentObsBuffer[i] ?? seriesBuffer[i] ?? datasetBuffer[i] ?? groupBuffer[i]);
            }

            csvWriter.NextRecord();
        }

        #region Private methods

        /// <summary>
        /// Initialize the CSV header for SDMX-CSV v1.0
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dataStructure"></param>
        protected override void WriteCsvHeader(IDataflowObject dataflow, IDataStructureObject dataStructure)
        {
            columnMap = new Dictionary<string, Column>();
            var index = 0;

            // DATAFLOW unless it is old test client format
            if (!_csvOptions.IsOldTestClientFormat)
            {
                csvWriter.WriteField(DATAFLOW_COLUMN_ID);
                index++;
            }

            // Dimensions
            foreach (var dim in dataStructure.DimensionList.Dimensions)
            {
                columnMap[GetDimId(dim.Id)] = new Column(dim.Id, index++, dim.TimeDimension, false);
                csvWriter.WriteField(GetColumn(dim));
            }


            foreach(var measure in dataStructure.Measures)
            {
                // VALUE
                columnMap[measure.Id] = new Column(measure.Id, index++, false, measure.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                csvWriter.WriteField(measure.Id);
            }
            

            // Attributes
            foreach (var attr in dataStructure.Attributes)
            {
                columnMap[GetAttrId(attr.Id)] = new Column(attr.Id, index++, false, attr.Representation?.TextFormat?.TextType?.IsNumericTextType ?? false);
                csvWriter.WriteField(GetColumn(attr));
            }

            datasetBuffer = new string[index];
            seriesBuffer = new string[index];
            currentObsBuffer = new string[index];
            groupBuffer = new string[index];
            datasetBuffer[0] = UrnUtil.GetUrnPostfix(dataflow.AgencyId, dataflow.Id, dataflow.Version);

            csvWriter.NextRecord();
        }

        private string GetColumn(IComponent component)
        {
            if (_csvOptions.CsvLabels.Equals(CsvLabels.GetFromEnum(CsvLabelsEnumType.Id)))
            {
                return component.Id;
            }

            var superObj = currentDsdSuperObject.GetComponentById(component.Id);

            return component.Id + ": " + _translator.GetTranslation(superObj.Concept.Names);
        }
        #endregion
    }
}
