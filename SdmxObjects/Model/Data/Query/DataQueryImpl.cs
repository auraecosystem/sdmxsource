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
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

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
        private readonly ISet<IDataProvider> _dataProviders;

        /// <summary>
        ///   The _data query selection groups.
        /// </summary>
        private readonly IList<IDataQuerySelectionGroup> _dataQuerySelectionGroups;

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

        #endregion

        // //FUNC This needs refactoring and thinking about
        // private DataQueryImpl(Set<DataQuerySelection> selections,
        // Date dateFrom,
        // Date dateTo,
        // Date lastUpdated,
        // DataQueryDetail dataQueryDetail,
        // Integer maxObs,
        // boolean orderAsc) {
        // this.dateFrom = dateFrom;
        // this.dateTo = dateTo;
        // this.lastUpdated = lastUpdated;
        // if(dataQueryDetail != null) {
        // this.dataQueryDetail = dataQueryDetail;
        // }
        // if(maxObs != null && maxObs < 0) {
        // throw new IllegalArgumentException("Data Query - Maximum observations can not be less then zero");
        // }
        // this.maxObs = maxObs;
        // this.orderAsc= orderAsc;
        // setSelections(selections);
        // }

        // public DataQueryImpl(string keyFamilyId, 
        // Set<DataQuerySelection> selections,
        // Date dateFrom,
        // Date dateTo,
        // Date lastUpdated,
        // DataQueryDetail dataQueryDetail,
        // Integer maxObs,
        // boolean orderAsc) {
        // this(selections, dateFrom, dateTo, lastUpdated,dataQueryDetail, maxObs, orderAsc);
        // this.keyFamilyId = keyFamilyId;
        // }

        // /**
        // * Query for all
        // * @param IdataStructure
        // */
        // public DataQueryImpl(DataStructureObject IdataStructure) {
        // this(null, null, null, null,null, null, true);
        // this.IdataStructure = IdataStructure;
        // }
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryImpl"/> class.
        /// </summary>
        /// <param name="dataStructureObject">
        /// The data structure object.
        /// </param>
        /// <param name="lastUpdated">
        /// The last updated.
        /// </param>
        /// <param name="dataQueryDetail">
        /// The data query detail.
        /// </param>
        /// <param name="maxObs">
        /// The max obs.
        /// </param>
        /// <param name="orderAsc">
        /// The order asc.
        /// </param>
        /// <param name="dataProviders">
        /// The data providers.
        /// </param>
        /// <param name="dataflowObject">
        /// The dataflow object.
        /// </param>
        /// <param name="dimensionAtObservation">
        /// The dimension at observation.
        /// </param>
        /// <param name="selections">
        /// The selections. 
        /// </param>
        /// <param name="dateFrom">
        /// The date from. 
        /// </param>
        /// <param name="dateTo">
        /// The date to. 
        /// </param>
        public DataQueryImpl(
            IDataStructureObject dataStructureObject, 
            ISdmxDate lastUpdated, 
            DataQueryDetail dataQueryDetail, 
            int maxObs, 
            bool orderAsc, 
            ISet<IDataProvider> dataProviders, 
            IDataflowObject dataflowObject, 
            string dimensionAtObservation, 
            ISet<IDataQuerySelection> selections, 
            DateTime dateFrom, 
            DateTime dateTo)
        {
            this._dataProviders = new HashSet<IDataProvider>();
            this._dataQuerySelectionGroups = new List<IDataQuerySelectionGroup>();
            this._dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);
            this._dimensionAtObservation = PrimaryMeasure.FixedId;
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }

            this._maxObs = maxObs;
            this._orderAsc = orderAsc;
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }

            this._dataflow = dataflowObject;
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
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryImpl"/> class.
        /// </summary>
        /// <param name="dataStructureObject">
        /// The data structure object. 
        /// </param>
        /// <param name="lastUpdated">
        /// The last updated. 
        /// </param>
        /// <param name="dataQueryDetail">
        /// The data query detail.
        /// </param>
        /// <param name="maxObs">
        /// The max obs.
        /// </param>
        /// <param name="orderAsc">
        /// The order asc.
        /// </param>
        /// <param name="dataProviders">
        /// The data providers.
        /// </param>
        /// <param name="dataflowObject">
        /// The dataflow object.
        /// </param>
        /// <param name="dimensionAtObservation">
        /// The dimension at observation.
        /// </param>
        /// <param name="selectionGroup">
        /// The selection group. 
        /// </param>
        public DataQueryImpl(
            IDataStructureObject dataStructureObject, 
            ISdmxDate lastUpdated, 
            DataQueryDetail dataQueryDetail, 
            int maxObs, 
            bool orderAsc, 
            ISet<IDataProvider> dataProviders, 
            IDataflowObject dataflowObject, 
            string dimensionAtObservation, 
            ICollection<IDataQuerySelectionGroup> selectionGroup)
        {
            this._dataProviders = new HashSet<IDataProvider>();
            this._dataQuerySelectionGroups = new List<IDataQuerySelectionGroup>();
            this._dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);
            this._dimensionAtObservation = PrimaryMeasure.FixedId;
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }

            this._maxObs = maxObs;
            this._orderAsc = orderAsc;
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }

            this._dataflow = dataflowObject;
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
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryImpl"/> class.
        /// </summary>
        /// <param name="dataStructureObject">
        /// The data structure object.
        /// </param>
        /// <param name="lastUpdated">
        /// The last updated.
        /// </param>
        /// <param name="dataQueryDetail">
        /// The data query detail.
        /// </param>
        /// <param name="maxObs">
        /// The max obs.
        /// </param>
        /// <param name="orderAsc">
        /// The order asc.
        /// </param>
        /// <param name="dataProviders">
        /// The data providers.
        /// </param>
        /// <param name="dataflowObject">
        /// The dataflow object.
        /// </param>
        /// <param name="dimensionAtObservation">
        /// The dimension at observation.
        /// </param>
        /// <param name="selectionGroup">
        /// The selection group. 
        /// </param>
        public DataQueryImpl(
            IDataStructureObject dataStructureObject, 
            ISdmxDate lastUpdated, 
            DataQueryDetail dataQueryDetail, 
            int maxObs, 
            bool orderAsc, 
            ISet<IDataProvider> dataProviders, 
            IDataflowObject dataflowObject, 
            string dimensionAtObservation, 
            params IDataQuerySelectionGroup[] selectionGroup)
        {
            this._dataProviders = new HashSet<IDataProvider>();
            this._dataQuerySelectionGroups = new List<IDataQuerySelectionGroup>();
            this._dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);
            this._dimensionAtObservation = PrimaryMeasure.FixedId;
            this._dataStructure = dataStructureObject;
            this._lastUpdated = lastUpdated;
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }

            this._maxObs = maxObs;
            this._orderAsc = orderAsc;
            if (dataProviders != null)
            {
                this._dataProviders = new HashSet<IDataProvider>(dataProviders);
            }

            this._dataflow = dataflowObject;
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
        }

        /// <summary>
        ///   Prevents a default instance of the <see cref="DataQueryImpl" /> class from being created.
        /// </summary>
        private DataQueryImpl()
        {
            this._dataProviders = new HashSet<IDataProvider>();
            this._dataQuerySelectionGroups = new List<IDataQuerySelectionGroup>();
            this._dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);
            this._dimensionAtObservation = PrimaryMeasure.FixedId;
        }

        #endregion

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
        /// The build empty query.
        /// </summary>
        /// <param name="dataStructureObject">
        /// The data structure object.
        /// </param>
        /// <param name="dataflow">
        /// The dataflow object.
        /// </param>
        /// <param name="dataQueryDetail">
        /// The data query detail.
        /// </param>
        /// <returns>
        /// The <see cref="IDataQuery"/> . 
        /// </returns>
        public static IDataQuery BuildEmptyQuery(
            IDataStructureObject dataStructureObject, IDataflowObject dataflow, DataQueryDetail dataQueryDetail)
        {
            var dataQuery = new DataQueryImpl
                { _dataStructure = dataStructureObject, _dataQueryDetail = dataQueryDetail, _dataflow = dataflow };
            dataQuery._dataQueryDetail = dataQueryDetail;
            return dataQuery;
        }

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