using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Util;

using CsvHelper;
using CsvHelper.Configuration;

using Org.Sdmxsource.Sdmx.DataParser.Engine.Reader;

using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CsvDataReaderEngine : AbstractDataReaderEngine
    {
        private CsvReader _csvReader;

        private Dictionary<string, int> _csvHeaders;
        private int _valueIndex = -1;
        private int _timeIndex = -1;
        private bool _readNextObservation = false;
        private List<KeyValuePair<string, Item>> _dimensions;
        private List<KeyValuePair<string, Item>> _obsAttributes;
        private List<IKeyValue> _datasetAttributes;

        private string[] _buffer;
        private string _seriesKey;
        private static readonly Regex urnRegex = new Regex(@"(.+):(.+)\(((\d+\.){1,2}\d+)\)", RegexOptions.Compiled);
        private const string IdLabelSeparator = ": ";
        private bool _containsIdsAndLabels;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CsvDataReaderEngine" /> class.
        ///     Initializes a new instance of the <see cref="AbstractSdmxDataReaderEngine" /> class.
        /// </summary>
        /// <param name="dataLocation">
        ///     The data Location.
        /// </param>
        /// <param name="objectRetrieval">
        ///     The SDMX Object Retrieval. giving the ability to retrieve DSDs for the datasets this
        ///     reader engine is reading.  This can be null if there is only one relevant DSD - in which case the
        ///     <paramref name="defaultDsd" /> should be provided.
        /// </param>
        /// <param name="defaultDataflow">
        ///     The default Dataflow. (Optional)
        /// </param>
        /// <param name="defaultDsd">
        ///     The default DSD. The default DSD to use if the <paramref name="objectRetrieval" /> is null, or
        ///     if the bean retrieval does not return the DSD for the given dataset.
        /// </param>
        /// <exception cref="System.ArgumentException">
        ///     AbstractDataReaderEngine expects either a ISdmxObjectRetrievalManager or a
        ///     IDataStructureObject to be able to interpret the structures
        /// </exception>
        public CsvDataReaderEngine(IReadableDataLocation dataLocation, ISdmxObjectRetrievalManager objectRetrieval, IDataflowObject defaultDataflow, IDataStructureObject defaultDsd) : base(dataLocation, objectRetrieval, defaultDataflow, defaultDsd)
        {
            Reset();
        }

        /// <summary>
        ///     Gets the attributes available for the current dataset
        /// </summary>
        /// <value> a copy of the list, returns an empty list if there are no dataset attributes </value>
        public override IList<IKeyValue> DatasetAttributes
        {
            get { return _datasetAttributes; }
        }

        /// <summary>
        ///     Creates a copy of this data reader engine, the copy is another iterator over the same source data
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> .
        /// </returns>
        public override IDataReaderEngine CreateCopy()
        {
            return new CsvDataReaderEngine(DataLocation, ObjectRetrieval, DefaultDataflow, DefaultDsd);
        }

        /// <summary>
        ///     The lazy load key.
        /// </summary>
        /// <returns>
        ///     The <see cref="IKeyable" />.
        /// </returns>
        protected override IKeyable LazyLoadKey()
        {
            var key         = BuildKey(_dimensions);

            return CreateKeyable(key, null, TimeFormat.GetFromEnum(TimeFormatEnumType.Null)); ;
        }

        /// <summary>
        ///     The lazy load observation.
        /// </summary>
        /// <returns>
        ///     The <see cref="IObservation" />.
        /// </returns>
        protected override IObservation LazyLoadObservation()
        {
            var attributes = BuildKey(_obsAttributes);
            var obsValue = _valueIndex != -1 ? _buffer[_valueIndex] : null;
            var obsTime = _timeIndex != -1 ? _buffer[_timeIndex] : null;

            return new ObservationImpl(
                CurrentKeyValue, 
                obsTime, 
                obsValue, 
                attributes,
                crossSectionValue:null
            );
        }

        /// <summary>
        ///     Moves the next dataset internal.
        /// </summary>
        /// <returns>
        ///     True if there is another <c>Dataset</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextDatasetInternal()
        {
            if (DatasetPosition > -1)
                return false;

            // read header row
            if (!Read())
                return false;

            var record = _csvReader.Context.Parser.Record;

            if (record != null && record.Any(x => x.Contains(IdLabelSeparator)))
            {
                _containsIdsAndLabels = true;
            }

            _csvHeaders = ReadHeaders(_csvReader.Context.Parser.Record);

            // read 1-st data row to obtain dataflow ID
            if (!Read())
                return false;

            DatasetHeader = GetHeader(_csvReader[0]);

            return true;
        }

        /// <summary>
        ///     Moves the next key-able (internal).
        /// </summary>
        /// <returns>
        ///     True if there is another <c>Key-able</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextKeyableInternal()
        {
            do
            {
                _buffer = _csvReader.Context.Parser.Record;

                if (IsNewSeriesKey())
                {
                    _readNextObservation = false;
                    _seriesKey = GetKey();
                    return true;
                }
            }
            while (Read());

            return false;
        }

        /// <summary>
        ///     Moves the next observation internal.
        /// </summary>
        /// <returns>
        ///     True if there is another <c>observation</c>; otherwise false.
        /// </returns>
        protected override bool MoveNextObservationInternal()
        {
            if (_readNextObservation && !Read())
                return false;

            _buffer = _csvReader.Context.Parser.Record;

            return _readNextObservation = !IsNewSeriesKey();
        }


        /// <summary>
        ///     Sets the current DSD.
        /// </summary>
        /// <param name="currentDsd">
        ///     The current DSD.
        /// </param>
        /// <exception cref="SdmxNotImplementedException">
        ///     Time series without time dimension
        /// </exception>
        protected override void SetCurrentDsd(IDataStructureObject currentDsd)
        {
            base.SetCurrentDsd(currentDsd);

            _buffer = _csvReader.Context.Parser.Record;
            _dimensions = new List<KeyValuePair<string, Item>>();
            _obsAttributes = new List<KeyValuePair<string, Item>>();
            var datasetAttribues = new List<KeyValuePair<string, Item>>();

            foreach (var dim in currentDsd.DimensionList.Dimensions)
            {
                if (!_csvHeaders.TryGetValue(dim.Id, out var index))
                {
                    throw new SdmxSemmanticException(
                        new SdmxSemmanticException(string.Join(",", currentDsd.DimensionList.Dimensions.Select(x => x.Id)) + ";" +
                                                   string.Join(",", currentDsd.Attributes.Select(x => x.Id))),
                        ExceptionCode.SdmxCsvMissingDimensions);
                }

                if (dim.TimeDimension)
                {
                    _timeIndex = index;
                }
                else
                {
                    _dimensions.Add(new KeyValuePair<string, Item>(dim.Id, new Item(index, true)));
                }
            }

            foreach (var attr in currentDsd.Attributes)
            {
                var attrList = attr.AttachmentLevel == AttributeAttachmentLevel.DataSet ? datasetAttribues : _obsAttributes;

                if (_csvHeaders.TryGetValue(attr.Id, out var index))
                {
                    attrList.Add(new KeyValuePair<string, Item>(attr.Id, new Item(index, attr.Representation?.TextFormat == null)));
                }
            }

            _datasetAttributes = BuildKey(datasetAttribues);
        }

        /// <summary>
        ///     Moves the read position back to the start of the Data Set (<see cref="IDataReaderEngine.KeyablePosition" /> moved
        ///     back to -1)
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            CloseStreams();

            var buffer = new char[9];

            using(var sr = new StreamReader(DataLocation.InputStream))
                sr.Read(buffer, 0, 9);

            DataLocation.InputStream.Position = 0;
           
            var marker = new string(buffer);

            if(!marker.Substring(0,8).Equals("DATAFLOW"))
                throw new InvalidOperationException("The DATAFLOW column is missing.");

            try
            {
                _csvReader = new CsvReader(
                    new StreamReader(DataLocation.InputStream), 
                    new CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        Delimiter = marker.Substring(8), 
                        HasHeaderRecord = false
                    });
            }
            catch (ConfigurationException ex)
            {
                throw new SdmxSemmanticException(ExceptionCode.SdmxCsvInvalidDelimiter, ex);
            }
        }

        private void CloseStreams()
        {
            if (_csvReader != null)
            {
                _csvReader.Dispose();
            }
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected override void Dispose(bool managed)
        {
            if (managed)
            {
                CloseStreams();

                if (DataLocation != null)
                {
                    DataLocation.Close();
                    DataLocation = null;
                }
            }

            base.Dispose(managed);
        }

        private Dictionary<string, int> ReadHeaders(string[] input)
        {
            var dict = new Dictionary<string, int>();

            for (var i = 1; i < input.Length; i++)
            {
                if (input[i].Equals("OBS_VALUE"))
                {
                    _valueIndex = i;
                    continue;
                }

                var header = SanitizeValue(input[i]);

                dict.Add(header, i);
            }

            return dict;
        }

        private string SanitizeValue(string str)
        {
            return string.IsNullOrEmpty(str) || !_containsIdsAndLabels
                ? str
                : str.Split(new[] {IdLabelSeparator}, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
        }

        private DatasetHeaderCore GetHeader(string urn)
        {
            urn = SanitizeValue(urn);
            var match = urnRegex.Match(urn);

            if(!match.Success)
                throw new InvalidOperationException(string.Format("Dataflow id is in a wrong format: [{0}], it should be 'AgencyId:DataflowId(Version)'", urn));

            var dataflowRef = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
            {
                MaintainableId = match.Groups[2].Value,
                AgencyId = match.Groups[1].Value,
                Version = match.Groups[3].Value
            };

            return new DatasetHeaderCore(null, null, new DatasetStructureReferenceCore(dataflowRef));
        }

        private bool IsNewSeriesKey()
        {
            return _seriesKey != GetKey();
        }

        private string GetKey()
        {
            return string.Join("_", _dimensions.Select(kvp => _buffer[kvp.Value.Index]));
        }

        private bool Read()
        {
            return HasNext = _csvReader.Read();
        }

        private List<IKeyValue> BuildKey(List<KeyValuePair<string, Item>> map)
        {
            return new List<IKeyValue>(
                map.Select(kvp => new KeyValueImpl(
                    kvp.Value.Sanitize ? SanitizeValue(_buffer[kvp.Value.Index]) : _buffer[kvp.Value.Index],
                    kvp.Key)));
        }
    }
}
