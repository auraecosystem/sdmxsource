// -----------------------------------------------------------------------
// <copyright file="DecoratedDataWriterEngine.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    /// <summary>
    /// DecoratedDataWriterEngine class.
    /// </summary>
    public abstract class DecoratedDataWriterEngine : IDataWriterEngine
    {
        /// <summary>
        /// The _codes for component map.
        /// </summary>
        protected Dictionary<string, IList<string>> codesForComponentMap;
        /// <summary>
        /// The _attribute list.
        /// </summary>
        private List<IKeyValue> _attributeList;

        /// <summary>
        /// The _current annotations.
        /// </summary>
        private IAnnotation[] _currentAnnotations;

        /// <summary>
        /// The _current key.
        /// </summary>
        private IKeyable _currentKey;

        /// <summary>
        /// The _flush dataset attributes required.
        /// </summary>
        private bool _flushDatasetAttributesRequired;

        /// <summary>
        /// The _flush key required.
        /// </summary>
        protected bool _flushKeyRequired;

        /// <summary>
        /// The _flush obs required.
        /// </summary>
        private bool _flushObsRequired;

        /// <summary>
        /// The _group name.
        /// </summary>
        private string _groupName;

        /// <summary>
        /// The _is closed.
        /// </summary>
        private bool _isClosed;

        /// <summary>
        /// The _key list.
        /// </summary>
        private List<IKeyValue> _keyList;

        /// <summary>
        /// The _obs concept id.
        /// </summary>
        protected string _obsConceptId;

        /// <summary>
        /// The _obs concept value.
        /// </summary>
        private string _obsConceptValue;

        /// <summary>
        /// The _obs value.
        /// </summary>
        private string _obsValue;

        /// <summary>
        /// Is new Dataset
        /// </summary>
        protected bool _isNewDataset;

        /// <summary>
        /// Initializes a new instance of the <see cref="DecoratedDataWriterEngine"/> class. 
        /// Initializes a new instance of <see cref="DecoratedDataWriterEngine"/> class.
        /// </summary>
        /// <param name="dwe">
        /// The dataWriterEngine.
        /// </param>
        public DecoratedDataWriterEngine(IDataWriterEngine dwe)
        {
            DataWriterEngine = dwe;
            CurrentPosition = DataPosition.Dataset;

            ClearCurrentKeys();
        }

        /// <summary>
        /// Gets or sets the current position.
        /// </summary>
        protected DataPosition CurrentPosition { get; set; }

        /// <summary>
        /// Gets or sets the dataflow.
        /// </summary>
        protected IDataflowObject Dataflow { get; set; }

        /// <summary>
        /// Gets or sets the DSD.
        /// </summary>
        protected IDataStructureObject DataStructureDefinition { get; set; }

        /// <summary>
        /// Gets or sets the data type.
        /// </summary>
        protected DataTypeRepresentation DataType { get; set; }

        /// <summary>
        /// Gets or sets the data writer engine.
        /// </summary>
        protected IDataWriterEngine DataWriterEngine { get; set; }

        /// <summary>
        /// Gets or sets the dimension at observation.
        /// </summary>
        protected string DimensionAtObservation { get; set; }

        /// <summary>
        /// Writes the footer.
        /// </summary>
        /// <param name="footer">
        /// The footer.
        /// </param>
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

        /// <summary>
        /// Disposes the object.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Closes writing of dataset object
        /// </summary>
        protected virtual void CloseDataSet(bool force)
        {}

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
        public virtual void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            CheckClosed();

            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            ClearCurrentKeys();

            _isNewDataset = Dataflow == null || Dataflow.Urn != dataflow.Urn;
            CloseDataSet(_isNewDataset);
            InitDataset(dataflow, dsd);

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

        protected virtual void InitDataset(IDataflowObject dataflow, IDataStructureObject dsd)
        {}

        /// <summary>
        /// Starts a group.
        /// </summary>
        /// <param name="groupId">
        /// The group id.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public virtual void StartGroup(string groupId, params IAnnotation[] annotations)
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
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public virtual void StartSeries(params IAnnotation[] annotations)
        {
            CheckClosed();
            FlushDatasetAttributes();
            FlushKey();
            FlushObs();
            CurrentPosition = DataPosition.SeriesKey;
            _currentAnnotations = annotations;
            _flushKeyRequired = true;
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
        /// Writes the group key value.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        public virtual void WriteGroupKeyValue(string id, string valueRen)
        {
            CheckClosed();
            CurrentPosition = DataPosition.GroupKeyAttribute;
            _flushKeyRequired = true;
            _keyList.Add(new KeyValueImpl(valueRen, id));
        }

        /// <summary>
        /// Writes the header.
        /// </summary>
        /// <param name="header">
        /// The header.
        /// </param>
        public virtual void WriteHeader(IHeader header)
        {
            CheckClosed();

            if (DataWriterEngine != null)
            {
                DataWriterEngine.WriteHeader(header);
            }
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
        public virtual void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (DimensionAtObservation.Equals(Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
            {
                throw new ArgumentException(
                    "Cannot write observation, as no observation concept id was given, and this is writing a flat dataset. "
                    + "Please use the method: writeObservation(String obsConceptId, String obsIdValue, String obsValue, AnnotationBean... annotations)");
            }

            WriteObservation(DimensionAtObservation, obsConceptValue, obsValue, annotations);
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obsConceptId">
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
        /// <param name="obsTime">
        /// The observation time.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="sdmxSwTimeFormat">
        /// The time format.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            CheckClosed();

            CurrentPosition = DataPosition.Observation;
            WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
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
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool disposable)
        {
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
                obs = new ObservationImpl(_currentKey, _obsConceptValue, _obsValue, _attributeList, null, _currentAnnotations);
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
        /// Writes the dataset attributes.
        /// </summary>
        /// <param name="datasetAttributes">
        /// The dataset attributes.
        /// </param>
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

            foreach (var attr in datasetAttributes)
            {
                DataWriterEngine.WriteAttributeValue(attr.Concept, attr.Code);
            }
        }

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">
        /// The key.
        /// </param>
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

                foreach (var kv in key.Key)
                {
                    DataWriterEngine.WriteSeriesKeyValue(kv.Concept, kv.Code);
                }
            }
            else
            {
                DataWriterEngine.StartGroup(key.GroupName);

                foreach (var kv in key.Key)
                {
                    DataWriterEngine.WriteGroupKeyValue(kv.Concept, kv.Code);
                }
            }

            foreach (var kv in key.Attributes)
            {
                DataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="observation">
        /// The observation.
        /// </param>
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

            foreach (var kv in observation.Attributes)
            {
                DataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
            }
        }

        /// <summary>
        /// The check closed.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Data Writer has already been closed and cannot have any more information written to it!</exception>
        private void CheckClosed()
        {
            if (_isClosed)
            {
                throw new InvalidOperationException("Data Writer has already been closed and cannot have any more information written to it!");
            }
        }

        /// <summary>
        /// The clear current keys.
        /// </summary>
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

        public void WriteComplexAttributeValue(IKeyValue keyValue)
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

            _attributeList.Add(keyValue);
            StoreComponentValue(keyValue);
        }

        public void WriteComplexMeasureValue(IKeyValue keyValue)
        {
            DataWriterEngine.WriteComplexMeasureValue(keyValue);
            StoreComponentValue(keyValue);
        }

        

        public void WriteMeasureValue(string id, string value)
        {
            DataWriterEngine.WriteMeasureValue(id, value);
            StoreComponentValue(id, value, false);
        }

        public void WriteObservation(string obsConceptValue, params IAnnotation[] annotations)
        {
            DataWriterEngine.WriteObservation(obsConceptValue, annotations);
            StoreComponentValue("TIME_PERIOD", obsConceptValue,false);
        }

        /// <summary>
        /// The store component value.
        /// </summary>
        /// <param name="componentId">
        /// The component id.
        /// </param>
        /// <param name="componentValue">
        /// The component value.
        /// </param>
        /// <param name="isDimension">
        /// Is dimension
        /// </param>
        protected virtual void StoreComponentValue(string componentId, string componentValue, bool isDimension)
        {
            if (codesForComponentMap.TryGetValue(componentId, out var componentValues) && !componentValues.Contains(componentValue))
            {
                codesForComponentMap[componentId].Add(componentValue);
            }
        }

        private void StoreComponentValue(IKeyValue keyValue)
        {
            if (codesForComponentMap.ContainsKey(keyValue.Concept))
            {
                foreach (var item in keyValue.ComplexNodeValues)
                {
                    if (!codesForComponentMap[keyValue.Concept].Contains(item.Code))
                    {
                        codesForComponentMap[keyValue.Concept].Add(item.Code);
                    }
                }
            }
        }
    }
}