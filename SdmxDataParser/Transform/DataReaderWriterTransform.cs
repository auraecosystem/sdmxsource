/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/



namespace org.sdmxsource.sdmx.dataparser.transform
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.DataParser.Transform;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;
    using Xml.Schema.Linq;


    /// <summary>
    /// DataReaderWriterTransform
    /// </summary>
    public class DataReaderWriterTransform : IDataReaderWriterTransform
    {
        public void CopyDatasetToWriter(IDataReaderEngine dataReaderEngine,
            IDataWriterEngine dataWriterEngine,
            String pivotDimension,
            bool includeObs,
            int maxObs,
            DateTime dataFrom,
            DateTime dateTo,
            bool includeHeader,
            bool closeOnCompletion)
        {
            CopyDatasetToWriter(null, dataReaderEngine, dataWriterEngine, pivotDimension, includeObs, maxObs,
                dataFrom, dateTo,
                includeHeader, closeOnCompletion, true);
        }


        public void CopyToWriter(IDataReaderEngine dataReaderEngine,
            IDataWriterEngine dataWriterEngine,
            bool includeObs,
            int maxObs,
            DateTime dateFrom,
            DateTime dateTo,
            bool copyHeader,
            bool closeWriter)
        {
            CopyToWriter(dataReaderEngine, dataWriterEngine, null, includeObs, -1, null, null, copyHeader, closeWriter);
        }


        public void CopyToWriter(IDataReaderEngine dataReaderEngine, IDataWriterEngine dataWriterEngine,
            bool includeHeader, bool closeOnCompletion)
        {
            CopyToWriter(dataReaderEngine, dataWriterEngine, null, true, -1, null, null, includeHeader,
                closeOnCompletion);
        }

        public void CopyToWriter(IDataReaderEngine dataReaderEngine, IDataWriterEngine dataWriterEngine,
            String pivotDimension, bool closeOnCompletion)
        {
            CopyToWriter(dataReaderEngine, dataWriterEngine, pivotDimension, true, -1, null, null, true,
                closeOnCompletion);
        }


        /// <summary>
        /// Determines whether [is header equal] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="two">The two.</param>
        /// <returns></returns>
        public bool IsHeaderEqual(IDatasetHeader one, IDatasetHeader two)
        {
            if (!ObjectUtil.Equivalent(one.Action, two.Action))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.DataProviderReference, two.DataProviderReference))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.DatasetId, two.DatasetId))
            {
                return false;
            }
            if (!IsHeaderEqual(one.DataStructureReference, two.DataStructureReference))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.PublicationPeriod, two.PublicationPeriod))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.PublicationYear, two.PublicationYear))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.ReportingBeginDate, two.ReportingBeginDate))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.ReportingEndDate, two.ReportingEndDate))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.ValidFrom, two.ValidFrom))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.ValidTo, two.ValidTo))
            {
                return false;
            }
            return true;
        }


        /**
	 * Writes the keyable to the data writer engine, if includeObs is true and DateTime from and to filter out all observation values for a key, then the key will not be written. 
	 */

        public void WriteKeyableToWriter(IDataReaderEngine dataReaderEngine, IDataWriterEngine dataWriterEngine,
            IKeyable keyable, int maxObs, DateTime dateFrom, DateTime dateTo)
        {
            bool writtenKey = false;
            bool filteredObs = false;
            string fromDateTimeFormatted = null;
            string toDateTimeFormatted = null;

            bool seriesKeysOnly = maxObs != null && maxObs == 0;
            if (keyable.Series && !seriesKeysOnly)
            {
                //Filter out the observations from the series
                bool hasMax = maxObs != null && maxObs > 0;
                List<IObservation> obsList = new List<IObservation>();
                IObservation obs = null;
                while (true)
                {
                    try
                    {
                        if (!dataReaderEngine.MoveNextObservation())
                        {
                            break;
                        }
                    }
                    catch (Exception th)
                    {
                        if (obs == null)
                        {
                            throw new SdmxException("Error occurred whilst trying to read first observation in key", th);
                        }
                        throw new SdmxException(
                            "Error occurred whilst trying to determine if series key had another observation, last successfully processed observation: " +
                            obs, th);
                    }
                    obs = dataReaderEngine.CurrentObservation;
                    if (dateFrom != null)
                    {
                        if (fromDateTimeFormatted == null)
                        {
                            var format = obs.ObsTimeFormat;
                            fromDateTimeFormatted = DateUtil.FormatDate(dateFrom, format);
                        }
                        if (obs.ObsTime.CompareTo(fromDateTimeFormatted) < 0)
                        {
                            filteredObs = true;
                            continue;
                        }
                    }
                    if (dateTo != null)
                    {
                        if (toDateTimeFormatted == null)
                        {
                            var format = obs.ObsTimeFormat;
                            toDateTimeFormatted = DateUtil.FormatDate(dateTo, format);
                        }
                        if (obs.ObsTime.CompareTo(toDateTimeFormatted) > 0)
                        {
                            filteredObs = true;
                            continue;
                        }
                    }
                    if (!writtenKey)
                    {
                        WriteKeyableToWriter(dataWriterEngine, keyable);
                        writtenKey = true;
                    }
                    if (!hasMax)
                    {
                        WriteObsToWriter(dataWriterEngine, keyable, obs);
                    }
                    else
                    {
                        obsList.Add(obs);
                    }
                }
                //There was a limit on the number of obs, so now only write out the to 'x' results
                if (obsList.Count > 0)
                {
                    obsList.Sort();
                    obsList.Reverse();
                    int loopCount = obsList.Count > maxObs ? maxObs : obsList.Count;
                    for (int i = 0; i < loopCount; i++)
                    {
                        WriteObsToWriter(dataWriterEngine, keyable, obsList[i]);
                    }
                }
                if (!filteredObs && !writtenKey)
                {
                    //If no observations were filtered and the key was not written, write the key out
                    WriteKeyableToWriter(dataWriterEngine, keyable);
                }
            }
            else
            {
                //Either it is not a series, or observations are not to be included, either way the key needs to be written out
                WriteKeyableToWriter(dataWriterEngine, keyable);
            }
        }


        public void WriteKeyableToWriter(IDataReaderEngine dataReaderEngine, IDataWriterEngine dataWriterEngine,
            IKeyable keyable, int maxObs)
        {
            WriteKeyableToWriter(dataReaderEngine, dataWriterEngine, keyable, maxObs);
        }


        public void WriteObsToWriter(IDataWriterEngine dataWriterEngine, IKeyable keyable, IObservation obs)
        {
            if (obs.CrossSection)
            {
                var crossSection = obs.CrossSectionalValue;
                if (crossSection == null)
                {
                    throw new SdmxSemmanticException(
                        "Dataset is cross sectional, missing cross section value for observation at time '" +
                        keyable.ObsTime);
                }
                dataWriterEngine.WriteObservation(crossSection.Concept, crossSection.Code, obs.ObservationValue,
                    getAnnotations(obs.Annotations));
            }
            else
            {
                dataWriterEngine.WriteObservation(DimensionObject.TimeDimensionFixedId, obs.ObsTime,
                    obs.ObservationValue, getAnnotations(obs.Annotations));
            }
            if (obs.Attributes != null)
            {
                foreach (IKeyValue kv in obs.Attributes)
                {
                    dataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
                }
            }
        }

        private IDatasetHeader CopyDatasetToWriter(
            IDatasetHeader previousDatasetHeader,
            IDataReaderEngine dataReaderEngine,
            IDataWriterEngine dataWriterEngine,
            String pivotDimension,
            bool includeObs,
            int maxObs,
            DateTime? dateFrom,
            DateTime? dateTo,
            bool includeHeader,
            bool closeOnCompletion,
            bool forceStartNewDataset)
        {
            try
            {
                if (includeHeader && dataReaderEngine.Header != null)
                {
                    dataWriterEngine.WriteHeader(dataReaderEngine.Header);
                }
                var datasetHeader = dataReaderEngine.CurrentDatasetHeader;

                var fromIsTimeSeries = datasetHeader.Timeseries;

                var dimensionAtObs = datasetHeader.DataStructureReference.DimensionAtObservation;
                if (pivotDimension == null ||
                    (fromIsTimeSeries && pivotDimension.Equals(DimensionObject.TimeDimensionFixedId)) ||
                    dimensionAtObs.Equals(pivotDimension))
                {
                    if (forceStartNewDataset ||
                        (previousDatasetHeader == null || !IsHeaderEqual(datasetHeader, previousDatasetHeader)))
                    {
                        dataWriterEngine.StartDataset(dataReaderEngine.Dataflow, dataReaderEngine.DataStructure,
                            datasetHeader);
                    }
                    foreach (var kv in dataReaderEngine.DatasetAttributes)
                    {
                        dataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
                    }
                    IKeyable currentKey = null;
                    while (true)
                    {
                        try
                        {
                            if (!dataReaderEngine.MoveNextKeyable())
                            {
                                break;
                            }
                            currentKey = dataReaderEngine.CurrentKey;
                        }
                        catch (Exception th)
                        {
                            if (currentKey == null)
                            {
                                throw new SdmxException("Error while trying read first series key", th);
                            }
                            throw new SdmxException(
                                "Error while trying to read next series/group in the DataSet.  The last sucessfully processed key was: " +
                                currentKey, th);
                        }

                        try
                        {
                            if (includeObs)
                            {
                                WriteKeyableToWriter(dataReaderEngine, dataWriterEngine, currentKey, maxObs,
                                    dateFrom.Value, dateTo.Value);
                            }
                            else
                            {
                                WriteKeyableToWriter(dataWriterEngine, currentKey);
                            }
                        }
                        catch (Exception th)
                        {
                            throw new SdmxException("Error occurred while processing " + currentKey, th);
                        }
                    }
                    return datasetHeader;
                }
                else
                {
                    //Modify the header to change the dimension at observation
                    string dsId = null;
                    IStructureReference structureRef = null;
                    Uri serviceUrl = null;
                    Uri structureUrl = null;

                    if (datasetHeader.DataStructureReference != null)
                    {
                        dsId = datasetHeader.DataStructureReference.Id;
                        structureRef = datasetHeader.DataStructureReference.StructureReference;
                        serviceUrl = datasetHeader.DataStructureReference.ServiceUrl;
                        structureUrl = datasetHeader.DataStructureReference.StructureUrl;
                    }
                    else
                    {
                        structureRef = dataReaderEngine.DataStructure.AsReference;
                    }

                    var dsStructureRef = new DatasetStructureReferenceCore(dsId, structureRef, serviceUrl, structureUrl,
                        pivotDimension);
                    var modifiedDatasetHeader = datasetHeader.ModifyDataStructureReference(dsStructureRef);

                    if (previousDatasetHeader == null || !IsHeaderEqual(datasetHeader, previousDatasetHeader))
                    {
                        dataWriterEngine.StartDataset(dataReaderEngine.Dataflow, dataReaderEngine.DataStructure,
                            modifiedDatasetHeader);
                    }
                    //The data reader is pivoting on a different dimension then the one we want to pivot on - start algorithm
                    //We are pivoting on a different dimension to the current pivot
                    Pivot(dataReaderEngine, dataWriterEngine, pivotDimension);
                    return modifiedDatasetHeader;
                }
            }
            finally
            {
                if (closeOnCompletion)
                {
                    dataWriterEngine.Close();
                }
            }
        }

        private void CopyToWriter(IDataReaderEngine dataReaderEngine,
            IDataWriterEngine dataWriterEngine,
            String pivotDimension,
            bool includeObs,
            int maxObs,
            DateTime? dateFrom,
            DateTime? dateTo,
            bool includeHeader,
            bool closeOnCompletion)
        {
            dataReaderEngine.Reset();
            var header = dataReaderEngine.Header;
            if (includeHeader && header != null)
            {
                dataWriterEngine.WriteHeader(header);
            }
            try
            {
                IDatasetHeader dsHeader = null;
                List<IKeyValue> attributeValues = null;
                while (dataReaderEngine.MoveNextDataset())
                {
                    bool startNewDataset = false;
                    if (dataReaderEngine.DatasetPosition > 0)
                    {
                        //CHECK PREVIOUS ATTS Vs CURRENT ATTS
                        startNewDataset = !ObjectUtil.ContainsAll(attributeValues, dataReaderEngine.DatasetAttributes);
                    }
                    attributeValues = dataReaderEngine.DatasetAttributes.ToList();
                    dsHeader = CopyDatasetToWriter(dsHeader, dataReaderEngine, dataWriterEngine, pivotDimension,
                        includeObs, maxObs,
                        dateFrom, dateTo, false, false, startNewDataset);
                }
            }
            finally
            {
                if (closeOnCompletion)
                {
                    dataWriterEngine.Close();
                }
            }
        }

        private IKeyable CreateNewKey(
            IKeyable keyable,
            string ignoreConcept,
            string includeNewConcept,
            string newConceptValue,
            bool movingToTimeSeries,
            bool movingFromTimeSeries,
            List<String> seriesAttributeConcepts)
        {
            var newKeyList = keyable.Key;
            IKeyValue removeKv = null;
            foreach (var kv in keyable.Key)
            {
                if (kv.Concept.Equals(ignoreConcept))
                {
                    removeKv = kv;
                    break;
                }
            }
            var newAttList = new List<IKeyValue>();
            foreach (var currentAttr in keyable.Attributes)
            {
                if (seriesAttributeConcepts.Contains(currentAttr.Concept))
                {
                    newAttList.Add(currentAttr);
                }
            }
            newKeyList.Remove(removeKv);
            if (movingToTimeSeries)
            {
                newKeyList.Add(new KeyValueImpl(keyable.ObsTime, DimensionObject.TimeDimensionFixedId));
            }
            else
            {
                newKeyList.Add(new KeyValueImpl(newConceptValue, includeNewConcept));
            }
            return new KeyableImpl(keyable.Dataflow, keyable.DataStructure, newKeyList, newAttList);
        }

        private IAnnotation[] getAnnotations(IList<IAnnotation> annotationList)
        {
            if (annotationList.Count == 0)
            {
                return null;
            }
            var annotationArr = new IAnnotation[annotationList.Count];
            for (int i = 0; i < annotationList.Count; i++)
            {
                annotationArr[i] = annotationList[i];
            }
            return annotationArr;
        }

        private string getKeyShortCode(IKeyable currentKey, string promoteCode, string ignoreConcept)
        {
            var returnString = "";
            foreach (var kv in currentKey.Key)
            {
                if (kv.Concept.Equals(ignoreConcept))
                {
                    continue;
                }
                returnString += kv.Code + ":";
            }
            returnString += promoteCode;
            return returnString;
        }

        private List<String> getObsAttributes(String pivotDimension, IDataStructureObject keyFamily)
        {
            List<String> returnList = new List<String>();
            foreach (var currentAttribute in keyFamily.GetObservationAttributes(pivotDimension))
            {
                returnList.Add(currentAttribute.Id);
            }
            return returnList;
        }

        private List<String> getSeriesAttributes(String pivotDimension, IDataStructureObject keyFamily)
        {
            List<String> returnList = new List<String>();
            foreach (var currentAttribute in keyFamily.GetSeriesAttributes(pivotDimension))
            {
                returnList.Add(currentAttribute.Id);
            }
            return returnList;
        }

        /**
	 * Checks everything but the id
	 * @return
	 */

        private bool IsHeaderEqual(IDatasetStructureReference one, IDatasetStructureReference two)
        {
            if (one == null)
            {
                if (two != null)
                {
                    return false;
                }
                return true;
            }
            if (two == null)
            {
                return false;
            }
            if (one.Timeseries != two.Timeseries)
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.StructureReference, two.StructureReference))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.ServiceUrl, two.ServiceUrl))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.StructureUrl, two.StructureUrl))
            {
                return false;
            }
            if (!ObjectUtil.Equivalent(one.DimensionAtObservation, two.DimensionAtObservation))
            {
                return false;
            }
            return true;
        }

        private void Pivot(IDataReaderEngine dataReaderEngine, IDataWriterEngine dataWriterEngine,
            string pivotDimension)
        {
            var outputMap = new Dictionary<string, IDataWriterEngine>();

            var datasetHeader = dataReaderEngine.CurrentDatasetHeader;

            var currentCrossSectionConcept = datasetHeader.DataStructureReference.DimensionAtObservation;
            var pivotIsTime = (pivotDimension.Equals(DimensionObject.TimeDimensionFixedId));
            var fromIsTimeSeries = datasetHeader.Timeseries;

            //Determine the series and observation attributes based on the new cross section, this is only possible if the data reader engine contains the keyFamily
            IDataStructureObject keyFamily = dataReaderEngine.DataStructure;
            List<string> seriesAttributeConcepts = null;
            List<string> obsAttributeConcepts = null;

            if (keyFamily != null)
            {
                //TODO what if there is no Key Family???
                seriesAttributeConcepts = getSeriesAttributes(pivotDimension, keyFamily);
                obsAttributeConcepts = getObsAttributes(pivotDimension, keyFamily);
            }

            var shortCodes = new HashSet<string>();

            var keyMap = new Dictionary<string, IKeyable>();
            var obsMap = new Dictionary<string, Set<IObservation>>();

            while (dataReaderEngine.MoveNextKeyable())
            {
                var key = dataReaderEngine.CurrentKey;
                if (!key.Series)
                {
                    // Copy the Group verbatim and continue loop. There is no more useful information that can be obtained from the group
                    WriteKeyableToWriter(dataReaderEngine, dataWriterEngine, key, 0);
                    continue;
                }
                var codeForPivot = pivotIsTime ? key.ObsTime : key.GetKeyValue(pivotDimension);

                while (dataReaderEngine.MoveNextObservation())
                {
                    var obs = dataReaderEngine.CurrentObservation;

                    var currentObsCode = fromIsTimeSeries ? obs.ObsTime : obs.CrossSectionalValue.Code;
                    var newKeyShortCode = getKeyShortCode(key, currentObsCode, pivotDimension);
                    var observations = obsMap[newKeyShortCode];
                    if (!shortCodes.Contains(newKeyShortCode))
                    {
                        shortCodes.Add(newKeyShortCode);
                        keyMap.Add(newKeyShortCode,
                            CreateNewKey(key, pivotDimension, currentCrossSectionConcept, currentObsCode, pivotIsTime,
                                fromIsTimeSeries, seriesAttributeConcepts));
                        observations = new Set<IObservation>();
                        obsMap.Add(newKeyShortCode, observations);
                    }
                    //TODO Obs Attributes
                    observations.Add(new ObservationImpl(key, codeForPivot, obs.ObservationValue, obs.Attributes));
                }
            }
            foreach (var currentKey in keyMap.Keys)
            {
                IKeyable key = keyMap[currentKey];
                WriteKeyableToWriter(dataWriterEngine, keyMap[currentKey]);
                foreach (var obs in obsMap[currentKey])
                {
                    WriteObsToWriter(dataWriterEngine, key, obs);
                }
            }
        }

        /**
	 * Writes the keyable to the datawriter engine
	 * @param dataWriterEngine
	 * @param keyable
	 */

        private void WriteKeyableToWriter(IDataWriterEngine dataWriterEngine, IKeyable keyable)
        {
            if (keyable.Series)
            {
                dataWriterEngine.StartSeries(getAnnotations(keyable.Annotations));
                foreach (var kv in keyable.Key)
                {
                    dataWriterEngine.WriteSeriesKeyValue(kv.Concept, kv.Code);
                }
                if (!keyable.TimeSeries)
                {
                    if (keyable.ObsTime == null)
                    {
                        throw new SdmxSemmanticException("Dataset is cross sectional, cross section is missing a time");
                    }
                    dataWriterEngine.WriteSeriesKeyValue(DimensionObject.TimeDimensionFixedId, keyable.ObsTime);
                }
            }
            else
            {
                dataWriterEngine.StartGroup(keyable.GroupName);
                foreach (var kv in keyable.Key)
                {
                    dataWriterEngine.WriteGroupKeyValue(kv.Concept, kv.Code);
                }
            }

            if (keyable.Attributes != null)
            {
                foreach (var kv in keyable.Attributes)
                {
                    dataWriterEngine.WriteAttributeValue(kv.Concept, kv.Code);
                }
            }
        }
    }
}