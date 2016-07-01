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
    /// 
    /// </summary>
    public class DecoratedDataWriterEngine : IDataWriterEngine
    {
        private bool _isClosed = false;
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

        /// <summary>
        /// 
        /// </summary>
        protected IDataWriterEngine DataWriterEngine { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected IDataflowObject Dataflow { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected IDataStructureObject DataStructureDefinition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected DataPosition CurrentPosition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected DataTypeRepresentation DataType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected string DimensionAtObservation { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected IAnnotation[] CurrentAnnotations { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dwe"></param>
        public DecoratedDataWriterEngine(IDataWriterEngine dwe)
        {
            DataWriterEngine = dwe;
            CurrentPosition = DataPosition.Dataset;

            ClearCurrentKeys();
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
            CurrentAnnotations = null;
        }

        private void CheckClosed()
        {
            if (_isClosed)
            {
                throw new Exception("Data Writer has already been closed and cannot have any more information written to it!");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dsd"></param>
        /// <param name="header"></param>
        /// <param name="annotations"></param>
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
        /// 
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
        /// 
        /// </summary>
        /// <param name="datasetAttributes"></param>
        protected virtual void WriteDatasetAttributes(IList<IKeyValue> datasetAttributes)
        {
            if (DataWriterEngine == null)
            {
                return;
            }

            foreach (IKeyValue attr in datasetAttributes)
            {
                DataWriterEngine.WriteAttributeValue(attr.Concept, attr.Code);
            }
        }

        /// <summary>
        /// Creates a Keyable (currentKey) and converts it to the mapped key, writing the new key to the writer
        /// </summary>
        protected void FlushKey()
        {
            if (!_flushKeyRequired)
            {
                return;
            }

            _currentKey = new KeyableImpl(Dataflow, DataStructureDefinition, _keyList, _attributeList, _groupName, CurrentAnnotations);
            WriteKey(_currentKey);
            ClearCurrentKeys();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        protected virtual void WriteKey(IKeyable key)
        {
            if (DataWriterEngine == null)
            {
                return;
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
        /// 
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
                obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributeList, CurrentAnnotations);
            }
            else
            {
                IKeyValue kv = new KeyValueImpl(_obsConceptValue, _obsConceptId);
                obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributeList, kv, CurrentAnnotations);
            }

            WriteObs(obs);
            ClearCurrentKeys();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obs"></param>
        protected virtual void WriteObs(IObservation obs)
        {
            if (DataWriterEngine == null)
            {
                return;
            }

            DataWriterEngine.WriteObservation(obs.ObsTime, obs.ObservationValue);

            foreach (IKeyValue kv in obs.Attributes)
            {
                DataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="annotations"></param>
        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.Group;
            _groupName = groupId;
            CurrentAnnotations = annotations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="valueRen"></param>
        public void WriteGroupKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.GroupKeyAttribute;
            _flushKeyRequired = true;
            _keyList.Add(new KeyValueImpl(valueRen, id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="annotations"></param>
        public virtual void StartSeries(params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.SeriesKey;
            CurrentAnnotations = annotations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="valueRen"></param>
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
        /// 
        /// </summary>
        public void Dispose()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="valueRen"></param>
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
        /// 
        /// </summary>
        /// <param name="obsConceptValue"></param>
        /// <param name="obsValue"></param>
        /// <param name="annotations"></param>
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
        /// 
        /// </summary>
        /// <param name="observationConceptId"></param>
        /// <param name="obsConceptValue"></param>
        /// <param name="obsValue"></param>
        /// <param name="annotations"></param>
        public virtual void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            CheckClosed();
            CurrentPosition = DataPosition.Observation;
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            _obsConceptId = observationConceptId;
            _obsConceptValue = obsConceptValue;
            _obsValue = obsValue;
            CurrentAnnotations = annotations;
            //dwe.writeObservation(obsIdValue, obsValue); //commented in original Java code
            _flushObsRequired = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obsTime"></param>
        /// <param name="obsValue"></param>
        /// <param name="sdmxSwTimeFormat"></param>
        /// <param name="annotations"></param>
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            CheckClosed();

            CurrentPosition = DataPosition.Observation;
            WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="header"></param>
        public virtual void WriteHeader(IHeader header)
        {
            CheckClosed();

            if (DataWriterEngine != null)
            {
                DataWriterEngine.WriteHeader(header);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="footer"></param>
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
    }
}
