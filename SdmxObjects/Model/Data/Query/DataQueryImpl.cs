// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataQueryImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The data query impl.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    ///   The data query impl.
    /// </summary>
    [Serializable]
    public class DataQueryImpl : IDataQuery
    {
        #region Fields

        /// <summary>
        ///   The _data providers.
        /// </summary>
        private readonly ISet<IDataProvider> _dataProviders = new HashSet<IDataProvider>();

        /// <summary>
        ///   The _data query selection groups.
        /// </summary>
        private readonly IList<IDataQuerySelectionGroup> _dataQuerySelectionGroups = new List<IDataQuerySelectionGroup>();

        /// <summary>
        ///   The _dimension at observation.
        /// </summary>
        private readonly string _dimensionAtObservation;

        /// <summary>
        ///   The _last updated.
        /// </summary>
        private readonly ISdmxDate _lastUpdated;

        /// <summary>
        ///   The _max obs.
        /// </summary>
        private readonly int _maxObs;

        /// <summary>
        ///   The _order asc.
        /// </summary>
        private readonly bool _orderAsc;

        /// <summary>
        ///   The _data query detail.
        /// </summary>
        private DataQueryDetail _dataQueryDetail;

        /// <summary>
        ///   The _data structure.
        /// </summary>
        private IDataStructureObject _dataStructure;

        /// <summary>
        ///   The _dataflow.
        /// </summary>
        private IDataflowObject _dataflow;

        private int _firstNObs;

        private int _lastNObs;

        #endregion

     
        #region Constructors and Destructors

        /// <summary>
        /// Build from a REST query and a bean retrival manager
        /// </summary>
        /// <param name="dataQuery"></param>
        /// <param name="retrievalManager"></param>
        /// <exception cref="ValidationException"></exception>
        public DataQueryImpl(IRestDataQuery dataQuery, ISdmxObjectRetrievalManager retrievalManager)
        {
            this._lastUpdated = dataQuery.UpdatedAfter;
            if (dataQuery.QueryDetail != null)
            {
                this._dataQueryDetail = dataQuery.QueryDetail;
            }

            this._firstNObs = dataQuery.FirstNObservations;
            this._lastNObs = dataQuery.LastNObsertations;
            if (ObjectUtil.ValidString(dataQuery.DimensionAtObservation))
            {
                this._dimensionAtObservation = dataQuery.DimensionAtObservation;
            }

            IDataflowObject dataflow = retrievalManager.GetDataflow(dataQuery.FlowRef.MaintainableReference);
            if (dataflow == null)
            {
                throw new ValidationException("Data Flow could not be found for query : " + dataQuery.FlowRef);
            }

            IDataStructureObject keyFamily =
                retrievalManager.GetDataStructure(dataflow.DataStructureRef.MaintainableReference);
            if (keyFamily == null)
            {
                throw new ValidationException("DSD could not be found for query : " + dataflow.DataStructureRef);
            }

            ISet<IDataProvider> dataProviders = new HashSet<IDataProvider>();
            if (dataQuery.ProviderRef != null)
            {
                ISet<IDataProviderScheme> dataProviderSchemes =
                    retrievalManager.GetDataProviderSchemeObjects(dataQuery.ProviderRef.MaintainableReference);
                foreach (IDataProviderScheme currentDpScheme in dataProviderSchemes)
                {
                    foreach (IDataProvider dataProvider in currentDpScheme.Items)
                    {
                        if (dataProvider.Id.Equals(dataQuery.ProviderRef.ChildReference.Id))
                        {
                            dataProviders.Add(dataProvider);
                        }
                    }
                }
            }
            ISet<IDataQuerySelection> selections = new HashSet<IDataQuerySelection>();
            if (dataQuery.QueryList.Count > 0)
            {
                int i = 0;
                foreach (IDimension dimension in keyFamily.GetDimensions(SdmxStructureEnumType.Dimension))
                {
                    if (dataQuery.QueryList.Count <= i)
                    {
                        throw new ValidationException(
                            "Not enough key values in query, expecting "
                            + keyFamily.GetDimensions(SdmxStructureEnumType.Dimension).Count + " got "
                            + dataQuery.QueryList.Count);
                    }
                    ISet<string> queriesForDimension = dataQuery.QueryList[i];
                    if (queriesForDimension != null && queriesForDimension.Count > 0)
                    {
                        IDataQuerySelection selectionsForDimension =
                            new DataQueryDimensionSelectionImpl(
                                ConceptRefUtil.GetConceptId(dimension.ConceptRef),
                                new HashSet<string>(queriesForDimension));
                        selections.Add(selectionsForDimension);
                    }
                    i++;
                }
            }

            if (ObjectUtil.ValidCollection(selections) || dataQuery.StartPeriod != null || dataQuery.EndPeriod != null)
            {
                _dataQuerySelectionGroups.Add(
                    new DataQuerySelectionGroupImpl(selections, dataQuery.StartPeriod, dataQuery.EndPeriod));
            }
            ValidateQuery();
        }

        private DataQueryImpl(
            IDataStructureObject dataStructure, IDataflowObject dataflowObject, DataQueryDetail dataQueryDetail)
        {
            this._dataStructure = dataStructure;
            this._dataQueryDetail = dataQueryDetail;
            this._dataflow = dataflowObject;
            ValidateQuery();
        }

        public static IDataQuery BuildEmptyQuery(
            IDataStructureObject dataStructure, IDataflowObject dataflowObject, DataQueryDetail dataQueryDetail)
        {
            return new DataQueryImpl(dataStructure, dataflowObject, dataQueryDetail);
        }

        /// <summary>
        ///   Full Constructor
        /// </summary>
        /// <param name="dataStructureObject"> </param>
        /// <param name="lastUpdated"> </param>
        /// <param name="dataQueryDetail"> </param>
        /// <param name="firstNObs"> </param>
        /// <param name="lastNObs"> </param>
        /// <param name="dataProviders"> </param>
        /// <param name="dataflow"> </param>
        /// <param name="dimensionAtObservation"> </param>
        /// <param name="selections"> </param>
        /// <param name="dateFrom"> </param>
        /// <param name="dateTo"> </param>
        public DataQueryImpl(
            IDataStructureObject dataStructureObject,
            ISdmxDate lastUpdated,
            DataQueryDetail dataQueryDetail,
            int firstNObs,
            int lastNObs,
            ISet<IDataProvider> dataProviders,
            IDataflowObject dataflow,
            string dimensionAtObservation,
            ISet<IDataQuerySelection> selections,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            this._dataStructure = dataStructureObject;
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }
            if (ObjectUtil.ValidCollection(selections) || dateFrom != null || dateTo != null)
            {
                ISdmxDate sdmxDateFrom = null;
                if (dateFrom != null)
                {
                    sdmxDateFrom = new SdmxDateCore(dateFrom, TimeFormatEnumType.Date);
                }
                ISdmxDate sdmxDateTo = null;
                if (dateFrom != null)
                {
                    sdmxDateTo = new SdmxDateCore(dateTo, TimeFormatEnumType.Date);
                }
                this._dataQuerySelectionGroups.Add(
                    new DataQuerySelectionGroupImpl(selections, sdmxDateFrom, sdmxDateTo));
            }
            this._dataflow = dataflow;
            this._lastUpdated = lastUpdated;
            this._dataQueryDetail = dataQueryDetail;
            if (dimensionAtObservation != null)
            {
                this._dimensionAtObservation = dimensionAtObservation;
            }
            this._firstNObs = firstNObs;
            this._lastNObs = lastNObs;
            ValidateQuery();
        }

        public DataQueryImpl(
            IDataStructureObject dataStructureObject,
            ISdmxDate lastUpdated,
            DataQueryDetail dataQueryDetail,
            int maxObs,
            bool orderAsc,
            ISet<IDataProvider> dataProviders,
            IDataflowObject dataflow,
            string dimensionAtObservation,
            ISet<IDataQuerySelection> selections,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }
            if (orderAsc)
            {
                this._firstNObs = maxObs;
            }
            else
            {
                this._lastNObs = maxObs;
            }
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }
            this._dataflow = dataflow;
            if (dimensionAtObservation != null)
            {
                this._dimensionAtObservation = dimensionAtObservation;
            }
            if (ObjectUtil.ValidCollection(selections) || dateFrom != null || dateTo != null)
            {
                ISdmxDate sdmxDateFrom = null;
                if (dateFrom != null)
                {
                    sdmxDateFrom = new SdmxDateCore(dateFrom, TimeFormatEnumType.Date);
                }
                ISdmxDate sdmxDateTo = null;
                if (dateFrom != null)
                {
                    sdmxDateTo = new SdmxDateCore(dateTo, TimeFormatEnumType.Date);
                }
                this._dataQuerySelectionGroups.Add(
                    new DataQuerySelectionGroupImpl(selections, sdmxDateFrom, sdmxDateTo));
            }
            ValidateQuery();
        }

        public DataQueryImpl(
            IDataStructureObject dataStructureObject,
            ISdmxDate lastUpdated,
            DataQueryDetail dataQueryDetail,
            int maxObs,
            bool orderAsc,
            ISet<IDataProvider> dataProviders,
            IDataflowObject dataflow,
            string dimensionAtObservation,
            ICollection<IDataQuerySelectionGroup> selectionGroup)
        {
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }
            if (orderAsc)
            {
                this._firstNObs = maxObs;
            }
            else
            {
                this._lastNObs = maxObs;
            }
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }
            this._dataflow = dataflow;
            if (dimensionAtObservation != null)
            {
                this._dimensionAtObservation = dimensionAtObservation;
            }
            if (selectionGroup != null)
            {
                foreach (IDataQuerySelectionGroup dqsg in selectionGroup)
                {
                    if (dqsg != null)
                    {
                        this._dataQuerySelectionGroups.Add(dqsg);
                    }
                }
            }
            ValidateQuery();
        }

        public DataQueryImpl(
            IDataStructureObject dataStructureObject,
            ISdmxDate lastUpdated,
            DataQueryDetail dataQueryDetail,
            int maxObs,
            bool orderAsc,
            ISet<IDataProvider> dataProviders,
            IDataflowObject dataflow,
            string dimensionAtObservation,
            params IDataQuerySelectionGroup[] selectionGroup)
        {
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }
            if (orderAsc)
            {
                this._firstNObs = maxObs;
            }
            else
            {
                this._lastNObs = maxObs;
            }
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }
            this._dataflow = dataflow;
            if (dimensionAtObservation != null)
            {
                this._dimensionAtObservation = dimensionAtObservation;
            }
            if (selectionGroup != null)
            {
                foreach (IDataQuerySelectionGroup dqsg in selectionGroup)
                {
                    if (dqsg != null)
                    {
                        this._dataQuerySelectionGroups.Add(dqsg);
                    }
                }
            }
            ValidateQuery();
        }


        #endregion

        private void ValidateQuery()
        {
            if (_dataflow == null)
            {
                throw new ArgumentException("Can not create DataQuery, Dataflow is required");
            }
            if (_dataStructure == null)
            {
                throw new ArgumentException("Can not create DataQuery, DataStructure is required");
            }
        }

        #region Public Properties

        /// <summary>
        ///   Gets the data provider.
        /// </summary>
        public virtual ISet<IDataProvider> DataProvider
        {
            get
            {
                return new HashSet<IDataProvider>(this._dataProviders);
            }
        }

        /// <summary>
        ///   Gets the data query detail.
        /// </summary>
        public virtual DataQueryDetail DataQueryDetail
        {
            get
            {
                return this._dataQueryDetail;
            }
        }

        /// <summary>
        ///   Gets the data structure.
        /// </summary>
        public virtual IDataStructureObject DataStructure
        {
            get
            {
                return this._dataStructure;
            }
        }

        /// <summary>
        ///   Gets the dataflow.
        /// </summary>
        public virtual IDataflowObject Dataflow
        {
            get
            {
                return this._dataflow;
            }
        }

        /// <summary>
        ///   Gets the last updated date.
        /// </summary>
        public virtual ISdmxDate LastUpdatedDate
        {
            get
            {
                return this._lastUpdated;
            }
        }

        public int LastNObservations
        {
            get
            {
                return _lastNObs;
            }
        }

        public int FirstNObservations
        {
            get
            {
                return _firstNObs;
            }
        }

        /// <summary>
        ///   Gets the max number obs.
        /// </summary>
        public virtual int MaxNumberObs
        {
            get
            {
                return this._maxObs;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether order asc.
        /// </summary>
        public virtual bool OrderAsc
        {
            get
            {
                return this._orderAsc;
            }
        }

        /// <summary>
        ///   Gets the selection groups.
        /// </summary>
        public virtual IList<IDataQuerySelectionGroup> SelectionGroups
        {
            get
            {
                return new List<IDataQuerySelectionGroup>(this._dataQuerySelectionGroups);
            }
        }

        #endregion

        #region Public Methods and Operators

     
        /// <summary>
        ///   The dimension at observation.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public virtual string DimensionAtObservation()
        {
            return this._dimensionAtObservation;
        }

        /// <summary>
        ///   The has selections.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasSelections()
        {
            return this._dataQuerySelectionGroups.Count > 0;
        }

        /// <summary>
        ///   The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("DataQueryImpl");

            // ADD QUERY FROM INFORMATION
            // ADD KEY FAMILY INFORMATION
            if (this._dataStructure != null)
            {
                sb.Append("\nKey Family  : ").Append(this._dataStructure.Urn);
            }

            if (this._dataflow != null)
            {
                sb.Append("\nDataflow : ").Append(this._dataflow.Urn);
            }

            // ADD SELECTION INFORMATION
            if (this.HasSelections())
            {
                string concat = string.Empty;

                foreach (IDataQuerySelectionGroup selectionGroup in this._dataQuerySelectionGroups)
                {
                    sb.Append(concat).Append("(").Append(selectionGroup).Append(")");
                    concat = "OR";
                }
            }

            return sb.ToString();
        }

        #endregion
    }
}