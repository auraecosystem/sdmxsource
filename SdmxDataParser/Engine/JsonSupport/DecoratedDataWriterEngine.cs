namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.DataParser.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// DecoratedDataWriterEngine class.
    /// </summary>
    public class DecoratedDataWriterEngine : IDataWriterEngine
    {
        private bool _isClosed;
        private string _groupName;
        private IList<IKeyValue> _keyList;
        private IList<IKeyValue> _attributeList;
        private string _obsConceptValue;
        private string _obsValue;
        private IKeyable _currentKey;
        private bool _flushDatasetAttributesRequired;
        private bool _flushKeyRequired;
        private bool _flushObsRequired;
        private string _obsConceptId;
        private IAnnotation[] _currentAnnotations;
        /// <summary>
        /// Gets or sets the data writer engine.
        /// </summary>
        protected IDataWriterEngine DataWriterEngine { get; set; }

        /// <summary>
        /// Gets or sets the dataflow.
        /// </summary>
        protected IDataflowObject Dataflow { get; set; }

        /// <summary>
        /// Gets or sets the dsd.
        /// </summary>
        protected IDataStructureObject DataStructureDefinition { get; set; }

        /// <summary>
        /// Gets or sets the current position.
        /// </summary>
        protected DataPosition CurrentPosition { get; set; }

        /// <summary>
        /// Gets or sets the data type.
        /// </summary>
        protected DataTypeRepresentation DataType { get; set; }

        /// <summary>
        /// Gets or sets the dimension at observation.
        /// </summary>
        protected string DimensionAtObservation { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="DecoratedDataWriterEngine"/> class.
        /// </summary>
        /// <param name="dwe">The dataWriterEngine.</param>
        public DecoratedDataWriterEngine(IDataWriterEngine dwe)
        {
            DataWriterEngine = dwe;
            CurrentPosition = DataPosition.Dataset;

            ClearCurrentKeys();
        }

        /// <summary>
        /// Starts a dataset with the data conforming to the DSD.
        /// </summary>
        /// <param name="dataflow">The dataflow.</param>
        /// <param name="dsd">The data structure definition.</param>
        /// <param name="header">The header.</param>
        /// <param name="annotations">The annotations.</param>
        public virtual void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            CheckClosed();

            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            ClearCurrentKeys();

            Dataflow = dataflow;
            DataStructureDefinition = dsd;

            CurrentPosition = DataPosition.Dataset;

            if (DataWriterEngine != null)
            {
                DataWriterEngine.StartDataset(dataflow, dsd, header, annotations);
            }

            if (header != null && header.DataStructureReference != null)
            {
                DimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(DimensionAtObservation))
            {
                DimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }

            DataType = DataTypeRepresentation.GetDataType(DimensionAtObservation);
        }


        /// <summary>
        /// Flushes the dataset attributes.
        /// </summary>
        protected void FlushDatasetAttributes()
        {
            if (!_flushDatasetAttributesRequired)
            {
                return;
            }

            WriteDatasetAttributes(_attributeList);
            _attributeList = new List<IKeyValue>();
            _flushDatasetAttributesRequired = false;
        }

        /// <summary>
        /// Writes the dataset attributes.
        /// </summary>
        /// <param name="datasetAttributes">The dataset attributes.</param>
        protected virtual void WriteDatasetAttributes(IList<IKeyValue> datasetAttributes)
        {
            if (DataWriterEngine == null)
            {
                return;
            }

            if (datasetAttributes == null)
            {
                throw new ArgumentNullException("datasetAttributes");
            }

            foreach (IKeyValue attr in datasetAttributes)
            {
                DataWriterEngine.WriteAttributeValue(attr.Concept, attr.Code);
            }
        }

        /// <summary>
        /// Creates a Keyable (currentKey) and converts it to the mapped key, writing the new key to the writer.
        /// </summary>
        protected void FlushKey()
        {
            if (!_flushKeyRequired)
            {
                return;
            }

            _currentKey = new KeyableImpl(Dataflow, DataStructureDefinition, _keyList, _attributeList, _groupName, _currentAnnotations);
            WriteKey(_currentKey);
            ClearCurrentKeys();
        }

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">The key.</param>
        protected virtual void WriteKey(IKeyable key)
        {
            if (DataWriterEngine == null)
            {
                return;
            }

            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            if (key.Series)
            {
                DataWriterEngine.StartSeries();

                foreach (IKeyValue kv in key.Key)
                {
                    DataWriterEngine.WriteSeriesKeyValue(kv.Concept, kv.Code);
                }
            }
            else
            {
                DataWriterEngine.StartGroup(key.GroupName);

                foreach (IKeyValue kv in key.Key)
                {
                    DataWriterEngine.WriteGroupKeyValue(kv.Concept, kv.Code);
                }
            }

            foreach (IKeyValue kv in key.Attributes)
            {
                DataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// Flushes the observation.
        /// </summary>
        protected void FlushObs()
        {
            if (!_flushObsRequired)
            {
                return;
            }

            IObservation obs;

            if (DataType.Equals(DataTypeRepresentationEnumType.TimeSeries))
            {
                obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributeList, _currentAnnotations);
            }
            else
            {
                IKeyValue kv = new KeyValueImpl(_obsConceptValue, _obsConceptId);
                obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributeList, kv, _currentAnnotations);
            }

            WriteObs(obs);
            ClearCurrentKeys();
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="observation">The observation.</param>
        protected virtual void WriteObs(IObservation observation)
        {
            if (DataWriterEngine == null)
            {
                return;
            }

            if (observation == null)
            {
                throw new ArgumentNullException("observation");
            }

            DataWriterEngine.WriteObservation(observation.ObsTime, observation.ObservationValue);

            foreach (IKeyValue kv in observation.Attributes)
            {
                DataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// Starts a group.
        /// </summary>
        /// <param name="groupId">The group id.</param>
        /// <param name="annotations">The annotations.</param>
        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.Group;
            _groupName = groupId;
            _currentAnnotations = annotations;
        }

        /// <summary>
        /// Writes the group key value.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="valueRen">The value.</param>
        public void WriteGroupKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.GroupKeyAttribute;
            _flushKeyRequired = true;
            _keyList.Add(new KeyValueImpl(valueRen, id));
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">The annotations.</param>
        public virtual void StartSeries(params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.SeriesKey;
            _currentAnnotations = annotations;
        }

        /// <summary>
        /// Writes the series key value.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="valueRen">The value.</param>
        public virtual void WriteSeriesKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.SeriesKey;
            if (!_flushKeyRequired)
            {
                FlushObs();
            }

            _flushKeyRequired = true;
            _keyList.Add(new KeyValueImpl(valueRen, id));
        }

        /// <summary>
        /// Disposes the object.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool disposable)
        {
        }

        /// <summary>
        /// Writes the attribute value.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="valueRen">The value.</param>
        public virtual void WriteAttributeValue(string id, string valueRen)
        {
            CheckClosed();

            if (CurrentPosition == DataPosition.SeriesKey)
            {
                CurrentPosition = DataPosition.SeriesKeyAttribute;
            }
            else if (CurrentPosition == DataPosition.Observation)
            {
                CurrentPosition = DataPosition.ObservationAttribute;
            }
            else if (CurrentPosition == DataPosition.GroupKey)
            {
                CurrentPosition = DataPosition.GroupKeyAttribute;
            }
            else if (CurrentPosition == DataPosition.Dataset)
            {
                CurrentPosition = DataPosition.DatasetAttribute;
                _flushDatasetAttributesRequired = true;
            }

            _attributeList.Add(new KeyValueImpl(valueRen, id));
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsConceptValue">The observation concept value.</param>
        /// <param name="obsValue">The observation value.</param>
        /// <param name="annotations">The annotations.</param>
        public virtual void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (DimensionAtObservation.Equals((Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value)))
            {
                throw new ArgumentException(
                    "Cannot write observation, as no observation concept id was given, and this is writing a flat dataset. " +
                    "Please use the method: writeObservation(String obsConceptId, String obsIdValue, String obsValue, AnnotationBean... annotations)");
            }

            WriteObservation(DimensionAtObservation, obsConceptValue, obsValue, annotations);
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsConceptId">The observation concept id.</param>
        /// <param name="obsConceptValue">The observation concept value.</param>
        /// <param name="obsValue">The observation value.</param>
        /// <param name="annotations">The annotations.</param>
        public virtual void WriteObservation(string obsConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            CheckClosed();
            CurrentPosition = DataPosition.Observation;
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            _obsConceptId = obsConceptId;
            _obsConceptValue = obsConceptValue;
            _obsValue = obsValue;
            _currentAnnotations = annotations;
            _flushObsRequired = true;
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsTime">The observation time.</param>
        /// <param name="obsValue">The observation value.</param>
        /// <param name="sdmxSwTimeFormat">The time format.</param>
        /// <param name="annotations">The annotations.</param>
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            CheckClosed();

            CurrentPosition = DataPosition.Observation;
            WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
        }

        /// <summary>
        /// Writes the header.
        /// </summary>
        /// <param name="header">The header.</param>
        public virtual void WriteHeader(IHeader header)
        {
            CheckClosed();

            if (DataWriterEngine != null)
            {
                DataWriterEngine.WriteHeader(header);
            }
        }

        /// <summary>
        /// Writes the footer.
        /// </summary>
        /// <param name="footer">The footer.</param>
        public virtual void Close(params IFooterMessage[] footer)
        {
            if (_isClosed)
            {
                return;
            }

            _isClosed = true;
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();

            if (DataWriterEngine != null)
            {
                DataWriterEngine.Close();
            }
        }

        private void ClearCurrentKeys()
        {
            _keyList = new List<IKeyValue>();
            _attributeList = new List<IKeyValue>();
            _groupName = null;
            _obsConceptValue = null;
            _obsValue = null;
            _flushDatasetAttributesRequired = false;
            _flushObsRequired = false;
            _flushKeyRequired = false;
            _currentAnnotations = null;
        }

        private void CheckClosed()
        {
            if (_isClosed)
            {
                throw new InvalidOperationException("Data Writer has already been closed and cannot have any more information written to it!");
            }
        }
    }
}
