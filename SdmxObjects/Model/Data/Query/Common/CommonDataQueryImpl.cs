using System;
using System.Collections.Generic;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Builder.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common
{
    /// <summary>
    ///     Common DataQuery Implentation
    /// </summary>
    public class CommonDataQueryImpl : BaseDataQuery, ICommonDataQuery
    {
        private readonly DataType _dataType;

        private readonly CommonDataQueryType _queryType;

        private readonly IDataStructureObject _dataStructure;

        private readonly IDataflowObject _dataflow;

        private readonly Boolean _includeHistory;

        private readonly bool _isMetadataAvailabilityNeeded;

        private readonly Boolean _annotationsRequested;

        private readonly int? _defaultLimit;

        private readonly IList<ITimeRange> _lastUpdatedDateTimeRange;

        private readonly ObservationAction _observationAction;

        private readonly string _dimensionAtObservation;

        private readonly DataQueryDetail _dataQueryDetail;

        private readonly IProvisionAgreementObject _provisionAgreement;

        private readonly int? _firstNObservations;

        private readonly int? _lastNObservations;

        private readonly List<IComplexDataQuerySelectionGroup> _selectionGroups;

        private readonly ISet<Api.Model.Objects.Base.IDataProvider> _dataProviders = new HashSet<Api.Model.Objects.Base.IDataProvider>();

        private CommonDataQueryImpl(CommonDataQueryBuilder builder)
        {
            this._dataType = builder._dataType;
            this._queryType = builder._queryType;
            this._dataStructure = builder._dataStructure;
            this._dataflow = builder._dataflow;
            this._includeHistory = builder._includeHistory;
            this._annotationsRequested = builder._annotationsRequested;
            this._defaultLimit = builder._defaultLimit;
            this._lastUpdatedDateTimeRange = builder._lastUpdatedDateTimeRange;
            this._observationAction = builder._observationAction;
            this._dimensionAtObservation = builder._dimensionAtObservation;
            this._dataQueryDetail = builder._dataQueryDetail;
            this._provisionAgreement = builder._provisionAgreement;
            this._firstNObservations = builder._firstNObservations;
            this._lastNObservations = builder._lastNObservations;
            this._selectionGroups = builder._selectionGroups;
        }

        public DataType DataType => _dataType;

        public CommonDataQueryType QueryType => _queryType;

        public IDataStructureObject DataStructure => _dataStructure;

        public IDataflowObject Dataflow => _dataflow;

        public int? DefaultLimit => _defaultLimit;

        public IList<ITimeRange> LastUpdatedDateTimeRange => _lastUpdatedDateTimeRange;

        public ObservationAction ObservationAction => _observationAction;

        public string DimensionAtObservation => _dimensionAtObservation;

        public DataQueryDetail DataQueryDetail => _dataQueryDetail;

        public IProvisionAgreementObject ProvisionAgreement => _provisionAgreement;

        public int? FirstNObservations => _firstNObservations;

        public int? LastNObservations => _lastNObservations;

        public List<IComplexDataQuerySelectionGroup> SelectionGroups => _selectionGroups;

        public ISet<Api.Model.Objects.Base.IDataProvider> DataProvider => _dataProviders;


        bool ICommonDataQuery.AnnotationsRequested()
        {
            return this._annotationsRequested;
        }

        bool ICommonDataQuery.IncludeHistory()
        {
            return this._includeHistory;
        }

        bool ICommonDataQuery.IsMetadataAvailabilityNeeded()
        {
            return this._isMetadataAvailabilityNeeded;
        }

        private bool IsMetadataAvailabilityNeeded { get; set; }

        /// <summary>
        ///     Gets a value indicating whether this query has one or more selection groups on it, false means the query is a query
        ///     for all.
        /// </summary>
        /// <returns>
        ///     The boolean
        /// </returns>
        public bool HasSelections()
        {
            return this._selectionGroups.Count > 0;
        }

        /// <summary>
        ///     Gets a set of strings which represent the component ids that are being queried on
        /// </summary>
        /// <returns>
        ///     The set of components
        /// </returns>
        protected override ISet<string> GetQueryComponentIds()
        {
            ISet<string> returnSet = new HashSet<string>();
            foreach (IComplexDataQuerySelectionGroup dqsg in this.SelectionGroups)
            {
                foreach (IComplexDataQuerySelection dqs in dqsg.Selections)
                {
                    returnSet.Add(dqs.ComponentId);
                }
            }

            return returnSet;
        }

        /// <summary>
        ///     Used for creating an instance of CommonDataQueryImpl
        /// </summary>
        public class CommonDataQueryBuilder
        {
            internal readonly DataType _dataType;

            internal readonly CommonDataQueryType _queryType;

            internal readonly IDataStructureObject _dataStructure;

            internal readonly IDataflowObject _dataflow;

            internal Boolean _includeHistory;

            internal Boolean _annotationsRequested;

            internal int? _defaultLimit;

            internal IList<ITimeRange> _lastUpdatedDateTimeRange;

            internal ObservationAction _observationAction;

            internal string _dimensionAtObservation;

            internal DataQueryDetail _dataQueryDetail;

            internal IProvisionAgreementObject _provisionAgreement;

            internal int? _firstNObservations;

            internal int? _lastNObservations;

            internal List<IComplexDataQuerySelectionGroup> _selectionGroups = new List<IComplexDataQuerySelectionGroup>();


            /// <summary>
            /// Constructor with required parameters. Use the builder methods for adding the rest of values
            /// </summary>
            /// <param name="queryType">
            /// The query Type.
            /// </param>
            /// <param name="dataType">
            /// the requested DATA TYPE
            /// </param>
            /// <param name="dataStructure">
            /// the data Structure
            /// </param>
            /// <param name="dataflow">
            /// the dataflow
            /// </param>
            public CommonDataQueryBuilder(CommonDataQueryType queryType, DataType dataType, IDataStructureObject dataStructure, IDataflowObject dataflow)
            {
                if(queryType != null)
                    this._queryType = queryType;

                this._dataType = dataType != null ? dataType : null;
                this._dataStructure = dataStructure != null ? dataStructure : null;
                this._dataflow = dataflow != null ? dataflow : null;
            }

            /// <summary>
            ///    set the includeHistory
            /// </summary>
            public CommonDataQueryBuilder includeHistory(bool includeHistory)
            {
                this._includeHistory = includeHistory;
                return this;
            }

            /// <summary>
            ///    set the annotationsRequested
            /// </summary>
            public CommonDataQueryBuilder annotationsRequested(bool annotationsRequested)
            {
                this._annotationsRequested = annotationsRequested;
                return this;
            }

            /// <summary>
            ///    set the default Limit
            /// </summary>
            public CommonDataQueryBuilder defaultLimit(int? defaultLimit)
            {
                this._defaultLimit = defaultLimit;
                return this;
            }

            /// <summary>
            ///    set the lastUpdatedDateTimeRange
            /// </summary>
            /// 
            public CommonDataQueryBuilder lastUpdatedDateTimeRange(IList<ITimeRange> lastUpdatedDateTimeRange)
            {
                this._lastUpdatedDateTimeRange = lastUpdatedDateTimeRange;
                return this;
            }

            /// <summary>
            ///    set the observationAction
            /// </summary>
            public CommonDataQueryBuilder observationAction(ObservationAction observationAction)
            {
                this._observationAction = observationAction;
                return this;
            }

            /// <summary>
            ///    set the dimensionAtObservation
            /// </summary>
            public CommonDataQueryBuilder dimensionAtObservation(string dimensionAtObservation)
            {
                this._dimensionAtObservation = dimensionAtObservation;
                return this;
            }

            /// <summary>
            ///    set the dataQueryDetail
            /// </summary>
            public CommonDataQueryBuilder dataQueryDetail(DataQueryDetail dataQueryDetail)
            {
                this._dataQueryDetail = dataQueryDetail;
                return this;
            }

            /// <summary>
            ///    set the provisionAgreement
            /// </summary>
            public CommonDataQueryBuilder provisionAgreement(IProvisionAgreementObject provisionAgreement)
            {
                this._provisionAgreement = provisionAgreement;
                return this;
            }

            /// <summary>
            ///    set the firstNObservations
            /// </summary>
            public CommonDataQueryBuilder firstNObservations(int? firstNObservations)
            {
                this._firstNObservations = firstNObservations;
                return this;
            }

            /// <summary>
            ///    set the firstNObservations
            /// </summary>
            public CommonDataQueryBuilder lastNObservations(int? lastNObservations)
            {
                this._lastNObservations = lastNObservations;
                return this;
            }

            /// <summary>
            ///    set the selectionGroups
            /// </summary>
            public CommonDataQueryBuilder selectionGroups(List<IComplexDataQuerySelectionGroup> selectionGroups)
            {
                this._selectionGroups = selectionGroups;
                return this;
            }

            /// <summary>
            ///    the builder
            /// </summary>
            public ICommonDataQuery Build()
            {
                //sets dimension at observation if none provided, or validates it if it is provided
                setOrValidateDimensionAtObservation();

                ICommonDataQuery commonDataQuery = new CommonDataQueryImpl(this);

                //validate the constructed instance
                validateCommonDataQuery(commonDataQuery);

                return commonDataQuery;
            }

            private static void validateCommonDataQuery(ICommonDataQuery commonDataQuery)
            {
                //validate includeHistory
                if (commonDataQuery.IncludeHistory())
                {

                    if (commonDataQuery.QueryType == CommonDataQueryType.SOAP)
                    {
                        throw new ArgumentException("Provided query type was SOAP but includeHistory is used only for REST queries");

                    }
                    else if (commonDataQuery.QueryType == CommonDataQueryType.REST && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwo)
                    {
                        throw new ArgumentException("includeHistory is not used for REST queries requesting sdmx schema 2.0");
                    }
                }

                // Validate observation action. REST and SOAP 2.0 requests do not have the observationAction
                if (commonDataQuery.QueryType == CommonDataQueryType.SOAP && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwoPointOne)
                {

                    if (commonDataQuery.ObservationAction == null)
                    {
                        throw new ArgumentNullException("It is required to set observation action for SOAP 2.1 queries");
                    }
                }
                else if (commonDataQuery.ObservationAction != null)
                {
                    throw new ArgumentException("Observation action should only be set for SOAP 2.1 queries");
                }

                // Validate provision agreement. Currently only supported for SOAP 2.1 queries
                if (!(commonDataQuery.QueryType == CommonDataQueryType.SOAP && commonDataQuery.DataType.SchemaVersion == SdmxSchemaEnumType.VersionTwoPointOne))
                {

                    if (commonDataQuery.ProvisionAgreement != null)
                    {
                        throw new ArgumentException("Provision Agreement is currently only set for SOAP 2.1 queries");
                    }
                }

                // Validate queried components
                validateQueryComponents(commonDataQuery);
            }

            /// <summary>
            /// Validates that the queried components (e.g. dimension/attributes) exist on the data structure
            /// </summary>
            private static void validateQueryComponents(ICommonDataQuery commonDataQuery)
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

                foreach (String currentComponetId in componentIds)
                {
                    if (commonDataQuery.DataStructure.GetComponent(currentComponetId) == null)
                    {                        
                        throw new SdmxSemmanticException("Data Structure '" + commonDataQuery.DataStructure.Urn + "' does not contain component with id: " + currentComponetId);
                    }
                }
            }


            /// <summary>
            ///     If no dimension at observation is set, then the following rules apply in the order specified:
            ///     <ol>
            ///     <li>Set to Time Dimension (if it exists)</li>
            ///     <li>Set to the first Measure Dimension (if one exists)</li>
            ///     <li>Set to AllDimensions</li>
            ///     </ol>
            ///  If the dimension at observation is set, then it is validated to exist
            ///
            /// </summary>
            private void setOrValidateDimensionAtObservation()
            {
                //NOTE this method is based on old BaseDataQuery.validateDimensionAtObservation()


                if (_dimensionAtObservation == null)
                {
                    if (_dataStructure.TimeDimension != null)
                    {
                        _dimensionAtObservation = _dataStructure.TimeDimension.Id;
                    }
                    else if (_dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension).Count > 0)
                    {
                        _dimensionAtObservation = _dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension)[0].Id;
                    }
                    else
                    {
                        _dimensionAtObservation = Org.Sdmxsource.Sdmx.Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value;
                    }
                }                
                else if (!_dimensionAtObservation.Equals(Org.Sdmxsource.Sdmx.Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
                {
                    IDimension dimension = _dataStructure.GetDimension(_dimensionAtObservation);
                    if (dimension == null)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (IDimension dim in _dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension, SdmxStructureEnumType.TimeDimension))
                        {
                            sb.Append(dim.Id + "\r\n");
                        }
                        throw new ArgumentNullException("Can not create DataQuery, The dimension at observation '" + _dimensionAtObservation + "' is not included in the Dimension list of the DSD.  Allowed values are " + sb.ToString());
                    }
                }

            }
        }




    }
}
