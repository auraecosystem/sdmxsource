using System;
using System.Collections.Generic;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    using System.IO;
    using System.Linq;
    using Api.Constants;
    using Api.Constants.InterfaceConstant;
    using Api.Engine;
    using Api.Manager.Retrieval;
    using Api.Model;
    using Api.Model.Header;
    using Api.Model.Objects.Base;
    using Api.Model.Objects.DataStructure;
    using Api.Model.SuperObjects.Codelist;
    using Api.Model.SuperObjects.DataStructure;
    using CsvHelper;
    using CsvHelper.Configuration;
    using Model;
    using SdmxObjects.Model.Data;
    using Sdmxsource.Util;
    using Translator;
    using Util.Date;

    /// <summary>
    /// This class is responsible for writing SDMX-Csv data messages.
    /// https://github.com/sdmx-twg/sdmx-csv/blob/develop/data-message/docs/sdmx-csv-field-guide.md
    /// https://github.com/sdmx-twg/sdmx-csv/blob/master/data-message/docs/sdmx-csv-field-guide.md
    /// </summary>
    public abstract class CsvDataWriterEngineBase : IDataWriterEngine
    {
        private readonly ISdmxSuperObjectRetrievalManager _superObjectRetrievalManager;
        private IDataStructureSuperObject _currentDsdSuperObject;
        private SdmxCsvOptions _csvOptions;
        private ITranslator _translator;
        protected DataPosition currentPosition;
        protected Dictionary<string, Column> columnMap;
        private string _dimensionAtObservation;

        private bool _datasetStarted = false;
        protected bool flushObsRequired = false;
        protected int obsevationValueIndex = -1;
        private bool _isClosed;

        protected string[] datasetBuffer;
        protected string[] seriesBuffer;
        protected string[] currentObsBuffer;
        protected readonly CsvWriter csvWriter;
        private readonly Dictionary<Dictionary<string, string>, List<KeyValuePair<string, string>>> _groupValues = new Dictionary<Dictionary<string, string>, List<KeyValuePair<string, string>>>();
        private Dictionary<string, string> _currentGroupKey =
            new Dictionary<string, string>();
        protected string[] groupBuffer;
        
        /// <summary>
        /// 
        /// </summary>
        public CsvDataWriterEngineBase(Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, SdmxCsvOptions options, ITranslator translator)
        {
            this.currentPosition = DataPosition.Dataset;
            this._superObjectRetrievalManager = superObjectRetrievalManager;
            this._csvOptions = options;
            this._translator = translator;

            this.csvWriter = new CsvWriter(new StreamWriter(outStream, options.Encoding), new CsvConfiguration()
            {
                Encoding = options.Encoding,
                Delimiter = new string(new[] { options.Delimiter }),
            });
        }

        /// <summary>
        /// Writes the closing tags along with the structure.
        /// </summary>
        /// <param name="footer">
        /// The footer.
        /// </param>
        public void Close(params IFooterMessage[] footer)
        {
            this.Dispose();
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (this._isClosed)
                return;

            this.FlushRow();

            if (this.csvWriter != null)
                this.csvWriter.Dispose();

            this._isClosed = true;
        }

        /// <summary>
        /// This method has no effect
        /// </summary>
        /// <param name="header">
        /// The header.
        /// </param>
        public void WriteHeader(IHeader header)
        { }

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
        public void StartDataset(IDataflowObject dataflow, IDataStructureObject dataStructure, IDatasetHeader header, params IAnnotation[] annotations)
        {
            this.CheckClosed();

            if (dataflow == null)
                throw new ArgumentNullException("dataflow");

            if (dataStructure == null)
                throw new ArgumentNullException("dataStructure");

            if (this._datasetStarted)
                throw new InvalidOperationException("Dataset has been already started");

            if (header != null && header.DataStructureReference != null)
            {
                this._dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(this._dimensionAtObservation))
            {
                this._dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }

            this._currentDsdSuperObject = this._superObjectRetrievalManager.GetDataStructureSuperObject(dataStructure.AsReference.MaintainableReference);

            this.WriteCsvHeader(dataflow, dataStructure);
            this._datasetStarted = true;
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void StartSeries(params IAnnotation[] annotations)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();
            this.FlushRow();
            this.ResetSeriesKey();
            this.ResetGroupBuffer();
            _currentGroupKey = new Dictionary<string, string>();

            this.currentPosition = DataPosition.SeriesKey;
        }

        /// <summary>
        /// Writes the series key value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public void WriteSeriesKeyValue(string id, string valueRen)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();
            this.FlushRow();

            if(this.currentPosition >= DataPosition.Observation)
                this.ResetSeriesKey();

            this.currentPosition = DataPosition.SeriesKey;

            Column column;

            if (!this.columnMap.TryGetValue(this.GetDimId(id), out column))
                throw new InvalidOperationException("Invalid Dimension: " + id);

            this.seriesBuffer[column.Index] = this.GetValue(valueRen, column);
            _currentGroupKey.Add(id, valueRen);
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
        public void WriteAttributeValue(string id, string valueRen)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();

            if(currentPosition == DataPosition.Group)
            {
                var attributeKeyValue = new KeyValuePair<string, string>(id, valueRen);
                if (!this._groupValues.ContainsKey(_currentGroupKey))
                {
                    this._groupValues.Add(_currentGroupKey, new List<KeyValuePair<string, string>>(){
                        attributeKeyValue });
                }
                else
                {
                    this._groupValues[_currentGroupKey].Add(attributeKeyValue);
                }
                return;
            }
            if(currentPosition == DataPosition.SeriesKey)
            {
                currentPosition = DataPosition.SeriesKeyAttribute;
            }

            Column column;

            if (!this.columnMap.TryGetValue(this.GetAttrId(id), out column))
                throw new InvalidOperationException("Invalid Attribute: " + id);

            var arr = this.seriesBuffer;

            if (this.currentPosition == DataPosition.Observation)
            {
                arr = this.currentObsBuffer;
            }
            else if (this.currentPosition == DataPosition.Dataset)
            {
                arr = this.datasetBuffer;
            }

            arr[column.Index] = this.GetValue(valueRen, column);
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
        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();
            _currentGroupKey = new Dictionary<string, string>();
            this.currentPosition = DataPosition.Group;
        }

        /// <summary>
        /// Writes the group key value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public void WriteGroupKeyValue(string id, string valueRen)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();
            this._currentGroupKey.Add(id, valueRen);
        }
        
        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsConceptValue">
        /// The observation concept value.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (this._dimensionAtObservation.Equals(DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
            {
                throw new ArgumentException(
                    "Cannot write observation, as no observation concept id was given, and this is writing a flat dataset. "
                    + "Please use the method: writeObservation(String obsConceptId, String obsIdValue, String obsValue, AnnotationBean... annotations)");
            }

            this.WriteObservation(this._dimensionAtObservation, obsConceptValue, obsValue, annotations);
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
        public abstract void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations);
        
        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsTime">
        /// The observation time.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="sdmxSwTimeFormat">
        /// The SDMX time format.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            this.WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
        }

        #region protected methods

        /// <summary>
        /// Initialize the CSV header for SDMX-CSV
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dataStructure"></param>
        protected abstract void WriteCsvHeader(IDataflowObject dataflow, IDataStructureObject dataStructure);

        protected string GetAttrId(string id)
        {
            return "ATTR::" + id;
        }

        protected string GetDimId(string id)
        {
            return "DIM::" + id;
        }

        protected string GetColumn(IComponent component)
        {
            if (!this._csvOptions.UseLabels)
                return component.Id;

            var superObj = this._currentDsdSuperObject.GetComponentById(component.Id);

            return component.Id + ": " + this._translator.GetTranslation(superObj.Concept.Names);
        }
        
        protected void GenerateGroupBuffer(string timeValue)
        {
            if (_currentGroupKey.ContainsKey(DimensionObject.TimeDimensionFixedId))
            {
                _currentGroupKey[DimensionObject.TimeDimensionFixedId] = timeValue;
            }

            var relevantKeys = this._groupValues.Keys.Where(x => x.Similar(_currentGroupKey)).ToList();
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
                    if (!this.columnMap.TryGetValue(this.GetAttrId(value.Key), out column))
                        throw new InvalidOperationException("Invalid Attribute: " + value.Key);
                    this.groupBuffer[column.Index] = this.GetValue(value.Value, column);
                }
            }
        }

        /// <summary>
        /// The check closed.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Data Writer has already been closed and cannot have any more information written to it!</exception>
        protected void CheckClosed()
        {
            if (this._isClosed)
            {
                throw new InvalidOperationException("Data Writer has already been closed and cannot have any more information written to it!");
            }
        }

        protected void CheckDatasetStarted()
        {
            if (!this._datasetStarted)
            {
                throw new InvalidOperationException("Dataset should be started first");
            }
        }

        protected void FlushRow()
        {
            if (!this.flushObsRequired)
                return;

            this.flushObsRequired = false;

            for (var i = 0; i < this.currentObsBuffer.Length; i++)
            {
                this.csvWriter.WriteField(this.currentObsBuffer[i] ?? this.seriesBuffer[i] ?? this.datasetBuffer[i] ?? this.groupBuffer[i]);
            }

            this.csvWriter.NextRecord();
        }

        protected string NormalizeTimeFormat(Column column, string dateStr)
        {
            return column == null || !column.IsTime || string.IsNullOrEmpty(dateStr) || !_csvOptions.UseNormalizedTime
                ? dateStr
                : DateUtil.FormatDate(DateUtil.FormatDateWithOffSet(dateStr, false), TimeFormatEnumType.Date);
        }

        #endregion

        #region Private methods

        private string GetValue(string value, Column column)
        {
            if (!this._csvOptions.UseLabels)
                return value;

            return column.GetCodeLabel(this._currentDsdSuperObject, this._translator, value);
        }

        private void ResetSeriesKey()
        {
            this.seriesBuffer = new string[this.seriesBuffer.Length];
        }

        private void ResetGroupBuffer()
        {
            this.groupBuffer = new string[this.groupBuffer.Length];
        }

        #endregion
        
        protected class Column
        {
            private bool _codelistInited;
            private ICodelistSuperObject _codelist;
            private string _id;
            public int Index { get; }
            public bool IsTime { get; }

            public Column(string id, int index, bool isTime = false)
            {
                this._id = id;
                this.Index = index;
                this.IsTime = isTime;
            }

            public string GetCodeLabel(IDataStructureSuperObject currentDsdSuperObject, ITranslator translator, string value)
            {
                if (!this._codelistInited)
                {
                    var superObj = currentDsdSuperObject.GetComponentById(this._id);
                    this._codelist = superObj.GetCodelist(true);
                    this._codelistInited = true;
                }

                if (this._codelist == null)
                    return value;

                var code = this._codelist.GetCodeByValue(value);

                if (code == null)
                    return value;

                return value + ": " + translator.GetTranslation(code.Names);
            }
        }
    }
}
