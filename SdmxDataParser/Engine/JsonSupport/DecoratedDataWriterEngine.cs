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
        protected IDataWriterEngine Dwe;
        protected IDataflowObject Flow;
        protected IDataStructureObject Dsd;
        private bool _isClosed = false;

        private string _groupName;
        private IList<IKeyValue> _key;
        private IList<IKeyValue> _attributes;
        private string _obsConceptValue;
        private string _obsValue;

        private IKeyable _currentKey;

        private bool _flushDatasetAttributesRequired;
        private bool _flushKeyRequired;
        private bool _flushObsRequired;

        protected DataPosition CurrentPosition = DataPosition.Dataset;

        protected DataTypeRepresentation DataType;

        private string _obsConceptId;
        protected string DimensionAtObservation;

        protected IAnnotation[] CurrentAnnotations;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dwe"></param>
        public DecoratedDataWriterEngine(IDataWriterEngine dwe)
        {
            Dwe = dwe;
            ClearCurrentKeys();
        }

        private void ClearCurrentKeys()
        {
            _key = new List<IKeyValue>();
            _attributes = new List<IKeyValue>();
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
        public virtual void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header,
            params IAnnotation[] annotations)
        {
            CheckClosed();

            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            ClearCurrentKeys();

            Flow = dataflow;
            Dsd = dsd;

            CurrentPosition = DataPosition.Dataset;

            if (Dwe != null)
            {
                Dwe.StartDataset(dataflow, dsd, header, annotations);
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
            if (_flushDatasetAttributesRequired)
            {
                WriteDatasetAttributes(_attributes);
                _attributes = new List<IKeyValue>();
                _flushDatasetAttributesRequired = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datasetAttributes"></param>
        protected virtual void WriteDatasetAttributes(IList<IKeyValue> datasetAttributes)
        {
            if (Dwe == null)
            {
                return;
            }

            foreach (IKeyValue attr in datasetAttributes)
            {
                Dwe.WriteAttributeValue(attr.Concept, attr.Code);
            }
        }

        /**
         * Creates a Keyable (currentKey) and converts it to the mapped key, writing the new key to the writer
         */

        /// <summary>
        /// 
        /// </summary>
        protected void FlushKey()
        {
            if (_flushKeyRequired)
            {
                _currentKey = new KeyableImpl(Flow, Dsd, _key, _attributes, _groupName, CurrentAnnotations);
                WriteKey(_currentKey);
                ClearCurrentKeys();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        protected virtual void WriteKey(IKeyable key)
        {
            if (Dwe == null)
            {
                return;
            }

            if (key.Series)
            {
                Dwe.StartSeries();

                foreach (IKeyValue kv in key.Key)
                {
                    Dwe.WriteSeriesKeyValue(kv.Concept, kv.Code);
                }
            }
            else
            {
                Dwe.StartGroup(key.GroupName);
                foreach (IKeyValue kv in key.Key)
                {
                    Dwe.WriteGroupKeyValue(kv.Concept, kv.Code);
                }
            }

            foreach (IKeyValue kv in key.Attributes)
            {
                Dwe.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected void FlushObs()
        {
            if (_flushObsRequired)
            {
                IObservation obs;
                if (DataType.Equals(DataTypeRepresentationEnumType.TimeSeries))
                {
                    obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributes, CurrentAnnotations);
                }
                else
                {
                    IKeyValue kv = new KeyValueImpl(_obsConceptValue, _obsConceptId);
                    obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributes, kv,
                        CurrentAnnotations);
                }

                WriteObs(obs);
                ClearCurrentKeys();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obs"></param>
        protected virtual void WriteObs(IObservation obs)
        {
            if (Dwe == null)
            {
                return;
            }

            Dwe.WriteObservation(obs.ObsTime, obs.ObservationValue);
            foreach (IKeyValue kv in obs.Attributes)
            {
                Dwe.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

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

        public void WriteGroupKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.GroupKeyAttribute;
            _flushKeyRequired = true;
            _key.Add(new KeyValueImpl(valueRen, id));
        }

        public virtual void StartSeries(params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.SeriesKey;
            CurrentAnnotations = annotations;
        }

        public virtual void WriteSeriesKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.SeriesKey;
            if (!_flushKeyRequired)
            {
                FlushObs();
            }

            _flushKeyRequired = true;
            _key.Add(new KeyValueImpl(valueRen, id));
        }


        public void Dispose()
        {
            throw new NotImplementedException();
        }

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

            _attributes.Add(new KeyValueImpl(valueRen, id));
        }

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

        /**
        * All of the write observations methods end up here
        */

        public virtual void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue,
            params IAnnotation[] annotations)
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

        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat,
            params IAnnotation[] annotations)
        {
            CheckClosed();

            CurrentPosition = DataPosition.Observation;
            WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
        }

        public virtual void WriteHeader(IHeader header)
        {
            CheckClosed();
            if (Dwe != null)
            {
                Dwe.WriteHeader(header);
            }
        }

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

            if (Dwe != null)
            {
                Dwe.Close();
            }
        }
    }
}
