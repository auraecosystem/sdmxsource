// -----------------------------------------------------------------------
// <copyright file="CommonDataQueryImpl.cs" company="EUROSTAT">
//   Date Created : 2024-11-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Util;

    /// <summary> 
    ///  Implementation of the <see cref="ICommonDataQuery"/>. Use the <see cref="CommonDataQueryBuilder"/> to create an instance 
    /// </summary> 
    public class CommonDataQuery : ICommonDataQuery
    {

        private readonly DataType _dataType;

        private readonly CommonDataQueryType _queryType;

        private readonly IList<IDataStructureObject> _dataStructures;

        private readonly IList<IDataflowObject> _dataflows;

        private readonly bool _includeHistory;

        private readonly bool _annotationsRequested;

        private readonly int _defaultLimit;

        private readonly IList<ITimeRange> _lastUpdatedDateTimeRange;

        private readonly ObservationAction _observationAction;

        private readonly string _dimensionAtObservation;

        private readonly DataQueryDetail _dataQueryDetail;

        private readonly Attributes _attributesQueryType;

        private readonly IList<string> _specificAttributes;

        private readonly Measures _measuresQueryType;

        private readonly IList<string> _specificMeasures;

        private readonly IProvisionAgreementObject _provisionAgreement;

        private readonly int _firstNObservations;

        private readonly int _lastNObservations;

        private readonly IList<IComplexDataQuerySelectionGroup> _selectionGroups;

        private readonly IList<ComponentFilter> _componentFilters;
        private readonly IList<ICommonTimePeriodFilter> _commonTimeFilters;

        private CommonDataQuery(CommonDataQueryBuilder builder)
        {

            _dataType = builder._dataType;
            _queryType = builder._queryType;
            _dataStructures = builder._dataStructures;
            _dataflows = builder._dataflows;
            _includeHistory = builder._includeHistory;
            _annotationsRequested = builder._annotationsRequested;
            _defaultLimit = builder._defaultLimit;
            _lastUpdatedDateTimeRange = builder._lastUpdatedDateTimeRange;
            _observationAction = builder._observationAction;
            _dimensionAtObservation = builder._dimensionAtObservation;
            _dataQueryDetail = builder._dataQueryDetail;
            _attributesQueryType = builder._attributesQueryType;
            _specificAttributes = builder._specificAttributes;
            _measuresQueryType = builder._measuresQueryType;
            _specificMeasures = builder._specificMeasures;
            _provisionAgreement = builder._provisionAgreement;
            _firstNObservations = builder._firstNObservations;
            _lastNObservations = builder._lastNObservations;
            _selectionGroups = builder._selectionGroups;
            _componentFilters = builder._componentFilters;
            _commonTimeFilters = builder._commonTimePeriodFilters;
        }

        /// <summary>
        ///  Get the DataType
        /// </summary>
        public DataType DataType => _dataType;

        /// <summary>
        ///  Get the QueryType
        /// </summary>
        public CommonDataQueryType QueryType => _queryType;

        /// <summary>
        ///  Get the DataStructures
        /// </summary>
        public IList<IDataStructureObject> DataStructures => _dataStructures;

        /// <summary>
        ///  Get the Dataflows
        /// </summary>
        public IList<IDataflowObject> Dataflows => _dataflows;

        /// <summary>
        ///  Get the IncludeHistory
        /// </summary>
        /// <returns></returns>
        public bool IncludeHistory => _includeHistory;

        /// <summary>
        ///  Get the AnnotationsRequested
        /// </summary>
        public bool AnnotationsRequested => _annotationsRequested;

        /// <summary>
        ///  Get the DefaultLimit
        /// </summary>
        public int DefaultLimit => _defaultLimit;


        /// <summary>
        ///  Get the LastUpdatedDateTimeRange
        /// </summary>
        /// <returns></returns>
        public IList<ITimeRange> LastUpdatedDateTimeRange => _lastUpdatedDateTimeRange;

        /// <summary>
        ///  Get the ObservationAction
        /// </summary>
        /// <returns></returns>
        public ObservationAction ObservationAction => _observationAction;

        /// <summary>
        ///  Get the DimensionAtObservation
        /// </summary>
        /// <returns></returns>
        public string DimensionAtObservation => _dimensionAtObservation;

        /// <summary>
        ///  Get the DataQueryDetail
        /// </summary>
        public DataQueryDetail DataQueryDetail => _dataQueryDetail;

        /// <summary> 
        ///  Gets the requested attributes for the query 
        /// </summary>
        /// <returns>
        ///  the Attributes type 
        /// </returns>    
        public Attributes Attributes => _attributesQueryType;

        /// <summary> 
        /// Gets the specific requested attributes for the query if the attributes param is ATTRIBUTES.SPECIFIC 
        /// </summary>
        /// <returns>
        /// a list of attributes to be used for the query 
        /// </returns> 
        public IList<string> SpecificAttributes => _specificAttributes;

        /// <summary>
        ///  Get the Measures
        /// </summary>      
        public Measures Measures => _measuresQueryType;

        /// <summary>
        ///  Get the SpecificMeasures
        /// </summary>
        public IList<string> SpecificMeasures => _specificMeasures;

        /// <summary>
        ///  Get the ProvisionAgreement
        /// </summary>
        public IProvisionAgreementObject ProvisionAgreement => _provisionAgreement;

        /// <summary>
        ///  Get the FirstNObservations
        /// </summary>
        public int FirstNObservations => _firstNObservations;

        /// <summary>
        ///  Get the LastNObservations
        /// </summary>
        public int LastNObservations => _lastNObservations;

        /// <summary>
        ///  Get the SelectionGroups
        /// </summary>
        public IList<IComplexDataQuerySelectionGroup> SelectionGroups => _selectionGroups;

        /// <summary>
        ///  Get the ComponentFilters
        /// </summary>
        public IList<ComponentFilter> ComponentFilters => _componentFilters;

        /// <summary>
        ///  Get the TimeFilters
        /// </summary>
        public IList<ICommonTimePeriodFilter> TimeFilters => _commonTimeFilters;

        /// <summary> 
        ///  Used for creating an instance of CommonDataQuery 
        /// </summary> 
        public class CommonDataQueryBuilder
        {

            internal readonly DataType _dataType;

            internal readonly CommonDataQueryType _queryType;

            internal readonly IList<IDataStructureObject> _dataStructures;

            internal readonly IList<IDataflowObject> _dataflows;

            internal bool _includeHistory;

            internal bool _annotationsRequested;

            internal int _defaultLimit;

            internal IList<ITimeRange> _lastUpdatedDateTimeRange;

            internal ObservationAction _observationAction;

            internal string _dimensionAtObservation;

            internal DataQueryDetail _dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full); //default

            internal Attributes _attributesQueryType = Attributes.GetFromEnum(AttributesEnumType.Dsd);//default

            internal IList<string> _specificAttributes = [];

            internal Measures _measuresQueryType = Measures.GetFromEnum(MeasuresEnumType.All); //default;

            internal IList<string> _specificMeasures = [];

            internal IProvisionAgreementObject _provisionAgreement;

            internal int _firstNObservations;

            internal int _lastNObservations;

            internal IList<IComplexDataQuerySelectionGroup> _selectionGroups = [];

            internal IList<ComponentFilter> _componentFilters = [];
            internal readonly IList<ICommonTimePeriodFilter> _commonTimePeriodFilters = [];

            /// <summary> 
            /// Constructor with required parameters. Use the builder methods for adding the rest of values 
            /// 
            /// </summary>
            /// <param name="queryType"> the COMMON_DATA_QUERY_TYPE 
            /// </param>
            /// <param name="dataType"> the requested DATA_TYPE 
            /// </param>
            /// <param name="dataStructures"> the dataStructure 
            /// </param>
            /// <param name="dataflows"> the dataflow 
            /// </param> 
            public CommonDataQueryBuilder(CommonDataQueryType queryType, DataType dataType,
                                          IList<IDataStructureObject> dataStructures, IList<IDataflowObject> dataflows)
            {
                _queryType = queryType;
                _dataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
                _dataStructures = dataStructures ?? throw new ArgumentNullException(nameof(dataStructures));
                _dataflows = dataflows ?? throw new ArgumentNullException(nameof(dataflows));
            }

            public CommonDataQueryBuilder SetIncludeHistory(bool includeHistory)
            {
                _includeHistory = includeHistory;

                return this;
            }

            public CommonDataQueryBuilder SetAnnotationsRequested(bool annotationsRequested)
            {
                _annotationsRequested = annotationsRequested;

                return this;
            }

            public CommonDataQueryBuilder SetDefaultLimit(int defaultLimit)
            {
                _defaultLimit = defaultLimit;

                return this;
            }

            public CommonDataQueryBuilder SetLastUpdatedDateTimeRange(IList<ITimeRange> lastUpdatedDateTimeRange)
            {
                _lastUpdatedDateTimeRange = lastUpdatedDateTimeRange;

                return this;
            }

            public CommonDataQueryBuilder SetObservationAction(ObservationAction observationAction)
            {
                _observationAction = observationAction;

                return this;
            }

            public CommonDataQueryBuilder SetDimensionAtObservation(string dimensionAtObservation)
            {
                _dimensionAtObservation = dimensionAtObservation;

                return this;
            }

            /// <summary> 
            ///  Sets the dataQueryDetail along with the default values for Attributes and Measures 
            /// </summary> 
            public CommonDataQueryBuilder SetDataQueryDetail1(DataQueryDetail dataQueryDetail)
            {
                if (dataQueryDetail == null)
                {
                    SetNonSpecificAttributes(Attributes.GetFromEnum(AttributesEnumType.Dsd));
                    SetNonSpecificMeasures(Measures.GetFromEnum(MeasuresEnumType.All));
                }
                else
                {
                    _dataQueryDetail = dataQueryDetail;

                    switch (dataQueryDetail.EnumType)
                    {
                        case DataQueryDetailEnumType.DataOnly:
                            SetNonSpecificAttributes(Attributes.GetFromEnum(AttributesEnumType.None));
                            SetNonSpecificMeasures(Measures.GetFromEnum(MeasuresEnumType.All));
                            break;
                        case DataQueryDetailEnumType.SeriesKeysOnly:
                            SetNonSpecificAttributes(Attributes.GetFromEnum(AttributesEnumType.None));
                            SetNonSpecificMeasures(Measures.GetFromEnum(MeasuresEnumType.None));
                            break;
                        case DataQueryDetailEnumType.NoData:
                            SetNonSpecificAttributes(Attributes.GetFromEnum(AttributesEnumType.Dsd));
                            SetNonSpecificMeasures(Measures.GetFromEnum(MeasuresEnumType.None));
                            break;
                        case DataQueryDetailEnumType.Full:
                        //default attributes param is FULL
                        //default measures param is ALL                           
                        default:
                            SetNonSpecificAttributes(Attributes.GetFromEnum(AttributesEnumType.Dsd));
                            SetNonSpecificMeasures(Measures.GetFromEnum(MeasuresEnumType.All));
                            break;
                    }
                }
                return this;
            }

            /// <summary> 
            /// </summary>
            /// <param name=" attributes"> a string representing the attributes query type if the type is non-specific. 
            ///                  If the attributes query type is specific, the attributes param represents the specific attribute values separated by commas "," 
            /// </param>
            /// <returns>
            /// the CommonDataQueryBuilder 
            /// </returns> 
            public CommonDataQueryBuilder SetAttributes(string attributes)
            {
                if (attributes == null)
                {
                    _attributesQueryType = Attributes.GetFromEnum(AttributesEnumType.Dsd);//default
                    return this;
                }
                Attributes attributesQueryType = Attributes.ParseString(attributes);
                _attributesQueryType = attributesQueryType;
                if (attributesQueryType == Attributes.GetFromEnum(AttributesEnumType.Specific))
                {
                    _specificAttributes = attributes.Split(',');
                }
                return this;
            }

            /// <summary> 
            /// ISet non-specific attributes query param 
            /// </summary>
            /// <param name=" attributesQueryType"> attributes query param 
            /// </param>
            /// <returns>
            /// the CommonDataQueryBuilder 
            /// </returns> 
            public CommonDataQueryBuilder SetNonSpecificAttributes(Attributes attributesQueryType)
            {
                _attributesQueryType = attributesQueryType;
                if (attributesQueryType == Attributes.GetFromEnum(AttributesEnumType.Specific))
                {
                    throw new ArgumentException("use specificAttributes method for specific attributes instead");
                }
                return this;
            }

            public CommonDataQueryBuilder SetSpecificAttributes(IList<string> specificAttributes)
            {
                _attributesQueryType = Attributes.GetFromEnum(AttributesEnumType.Specific);
                _specificAttributes = specificAttributes;
                return this;
            }

            /// <summary> 
            /// </summary>
            /// <param name=" measures"> a string representing the measures query type if the type is non-specific. 
            ///  If the measures query type is specific, the measures param represents the specific measure values separated by commas "," 
            /// </param>
            /// <returns>
            ///  the CommonDataQueryBuilder 
            /// </returns> 
            public CommonDataQueryBuilder SetMeasures(string measures)
            {
                if (measures == null)
                {
                    return this;
                }
                Measures measuresQueryType = Measures.ParseString(measures);
                _measuresQueryType = measuresQueryType;
                if (measuresQueryType == MeasuresEnumType.Specific)
                {
                    _specificMeasures = measures.Split(',');
                }
                return this;
            }

            /// <summary> 
            /// ISet non-specific measures query param 
            /// </summary>
            /// <param name=" measuresQueryType"> measures query param 
            /// </param>
            /// <returns>
            /// the CommonDataQueryBuilder 
            /// </returns> 
            public CommonDataQueryBuilder SetNonSpecificMeasures(Measures measuresQueryType)
            {
                _measuresQueryType = measuresQueryType;
                if (measuresQueryType == Measures.GetFromEnum(MeasuresEnumType.Specific))
                {
                    throw new ArgumentException("use specificMeasures method for specific measures instead");
                }
                return this;
            }

            public CommonDataQueryBuilder SetSpecificMeasures(IList<string> specificMeasures)
            {
                _measuresQueryType = Measures.GetFromEnum(MeasuresEnumType.Specific);
                _specificMeasures = specificMeasures;
                return this;
            }

            public CommonDataQueryBuilder SetProvisionAgreement(IProvisionAgreementObject provisionAgreement)
            {
                _provisionAgreement = provisionAgreement;
                return this;
            }

            public CommonDataQueryBuilder SetFirstNObservations(int firstNObservations)
            {
                _firstNObservations = firstNObservations;
                return this;
            }

            public CommonDataQueryBuilder SetLastNObservations(int lastNObservations)
            {
                _lastNObservations = lastNObservations;
                return this;
            }

            public CommonDataQueryBuilder SetSelectionGroups(IList<IComplexDataQuerySelectionGroup> selectionGroups)
            {
                _selectionGroups = selectionGroups;
                return this;
            }

            public CommonDataQueryBuilder ComponentFilters(IList<ComponentFilter> componentFilters)
            {
                _componentFilters = componentFilters;
                return this;
            }

            public CommonDataQuery Build()
            {
                //sets dimension at observation if none provided, or validates it if it is provided
                SetOrValidateDimensionAtObservation();

                CommonDataQuery commonDataQuery = new CommonDataQuery(this);

                //validate the constructed instance
                ValidateCommonDataQuery(commonDataQuery);

                return commonDataQuery;
            }

            private static void ValidateCommonDataQuery(CommonDataQuery commonDataQuery)
            {

                //validate includeHistory
                if (commonDataQuery.IncludeHistory)
                {

                    if (commonDataQuery.QueryType == CommonDataQueryType.Soap)
                    {
                        throw new ArgumentException("Provided query type was Soap but includeHistory is used only for Rest queries");

                    }
                    else if (commonDataQuery.QueryType == CommonDataQueryType.Rest && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwo)
                    {
                        throw new ArgumentException("includeHistory is not used for Rest queries requesting sdmx schema 2.0");
                    }
                }

                // Validate observation action. REST and SOAP 2.0 requests do not have the observationAction
                if (commonDataQuery.QueryType == CommonDataQueryType.Soap && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwoPointOne)
                {

                    if (commonDataQuery.ObservationAction == null)
                    {
                        throw new ArgumentException("It is required to set observation action for Soap 2.1 queries");
                    }
                }
                else if (commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwo)
                {
                    if (commonDataQuery.ObservationAction != null)
                    {
                        throw new ArgumentException("Observation action should only be set for Soap/REST 2.1 queries");
                    }
                }

                // Validate provision agreement. Currently only supported for SOAP 2.1 queries
                if (!(commonDataQuery.QueryType == CommonDataQueryType.Soap && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwoPointOne))
                {

                    if (commonDataQuery.ProvisionAgreement != null)
                    {
                        throw new ArgumentException("Provision Agreement is currently only set for Soap 2.1 queries");
                    }
                }

                // Validate queried components
                ValidateQueryComponents(commonDataQuery);

                // other validations
                if (commonDataQuery.Attributes == Attributes.GetFromEnum(AttributesEnumType.Specific) && !ObjectUtil.ValidCollection(commonDataQuery.SpecificAttributes))
                {
                    throw new ArgumentException("ATTRIBUTES.Specific was set but no specific attribute values were provided");
                }
                else if (commonDataQuery.Attributes != Attributes.GetFromEnum(AttributesEnumType.Specific) && ObjectUtil.ValidCollection(commonDataQuery.SpecificAttributes))
                {
                    throw new ArgumentException("specific attribute values were provided but Attributes type was set to a different type than Attributes.Specific");
                }
                if (commonDataQuery.Measures == Measures.GetFromEnum(MeasuresEnumType.Specific) && !ObjectUtil.ValidCollection(commonDataQuery.SpecificMeasures))
                {
                    throw new ArgumentException("MEASURES.Specific was set but no specific measure values were provided");
                }
                else if (commonDataQuery.Measures != Measures.GetFromEnum(MeasuresEnumType.Specific) && ObjectUtil.ValidCollection(commonDataQuery.SpecificMeasures))
                {
                    throw new ArgumentException("specific measure values were provided but Measures type was set to a different type than Measures.Specific");
                }
            }

            /// <summary> 
            /// Validates that the queried components (e.g. dimension/attributes) exist on the data structure 
            /// </summary> 
            private static void ValidateQueryComponents(CommonDataQuery commonDataQuery)
            {

                //NOTE this method is based on old BaseDataQuery.validateQueryComponents();

                ISet<string> componentIds = new HashSet<string>();
                foreach (IComplexDataQuerySelectionGroup dqsg in commonDataQuery.SelectionGroups)
                {
                    foreach (IComplexDataQuerySelection dqs in dqsg.Selections)
                    {
                        componentIds.Add(dqs.ComponentId);
                    }
                }

                foreach (string currentComponetId in componentIds)
                {
                    foreach (IDataStructureObject dataStructure in commonDataQuery.DataStructures)
                    {
                        if (dataStructure.GetComponent(currentComponetId) == null)
                        {
                            throw new SdmxSemmanticException("Data Structure '" + dataStructure.Urn + "' does not contain component with id: " + currentComponetId);
                        }
                    }

                }
            }

            /// <summary> 
            /// If no dimension at observation is set, then the following rules apply in the order specified: 
            /// <ol> 
            ///  <li>ISet to Time Dimension (if it exists)</li> 
            ///  <li>ISet to the first Measure Dimension (if one exists)</li> 
            ///  <li>ISet to AllDimensions</li> 
            /// </ol> 
            /// 
            /// If the dimension at observation is set, then it is validated to exist 
            /// </summary> 
            private void SetOrValidateDimensionAtObservation()
            {

                //NOTE this method is based on old BaseDataQuery.validateDimensionAtObservation()

                if (_dimensionAtObservation == null)
                {
                    foreach (IDataStructureObject dataStructure in _dataStructures)
                    {
                        if (dataStructure.TimeDimension != null)
                        {
                            _dimensionAtObservation = dataStructure.TimeDimension.Id;
                        }
                        else if (dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension).Count > 0)
                        {
                            _dimensionAtObservation = dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension)[0].Id;
                        }
                        else
                        {
                            _dimensionAtObservation = Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value;
                        }
                    }
                }
                else if (!_dimensionAtObservation.Equals(Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
                {
                    IList<IDataStructureObject> invalidStructures = new List<IDataStructureObject>();
                    IList<IDataflowObject> invalidDataflows = new List<IDataflowObject>();
                    for (int i = 0; i < _dataStructures.Count; i++)
                    {
                        IDataStructureObject dataStructure = _dataStructures[i];
                        IDimension dimension = dataStructure.GetDimension(_dimensionAtObservation);
                        if (dimension == null)
                        {
                            if (_dataStructures.Count == 1)
                            {
                                StringBuilder sb = new StringBuilder();
                                foreach (IDimension dim in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension, SdmxStructureEnumType.TimeDimension))
                                {
                                    sb.Append(dim.Id + Environment.NewLine);
                                }
                                throw new ArgumentException("Can not create DataQuery, The dimension at observation '" + _dimensionAtObservation + "' is not included in the Dimension list of the Dsd.  Allowed values are " + sb.ToString());
                            }
                            else
                            {
                                invalidStructures.Add(dataStructure);
                                invalidDataflows.Add(_dataflows[i]);
                            }
                        }
                    }
                    //if there are multiple datasets at the query and for some of them the dimension at observation is not included,
                    // keep the rest, dont stop the process
                    foreach (IDataflowObject dataflowObject in invalidDataflows)
                    {
                        _dataflows.Remove(dataflowObject);
                    }
                    foreach (IDataStructureObject dataStructure in invalidStructures)
                    {
                        _dataStructures.Remove(dataStructure);
                    }
                }
            }


            public CommonDataQueryBuilder TimeFilters(IList<ICommonTimePeriodFilter> commonTimePeriodFilters)
            {
                _commonTimePeriodFilters.AddAll(commonTimePeriodFilters);
                return this;

            }
        }
    }

}