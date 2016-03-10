// -----------------------------------------------------------------------
// <copyright file="DataQueryFluentBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class DataQueryFluentBuilder : IDataQueryFluentBuilder
    {
        private IDataflowObject _dataflow;

        private ISet<IDataProvider> _dataProviders = new HashSet<IDataProvider>();

        private IDataQuery _dataQuery;

        private DataQueryDetail _dataQueryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);

        private ICollection<IDataQuerySelectionGroup> _dataQuerySelectionGroup;

        private ISet<IDataQuerySelection> _dataQuerySelections;

        private IDataStructureObject _dataStructure;

        private DateTime? _dateFrom; // value type

        private DateTime? _dateTo;

        private string _dimensionAtObservation;

        private int? _firstNObs;

        private int _lastNObs;

        private ISdmxDate _lastUpdated;

        private int? _maxObs;

        private bool _orderAsc;

        public IDataQuery Build()
        {
            if (this._dataQuerySelectionGroup != null)
            {
                return new DataQueryImpl(
                    this._dataStructure, 
                    this._lastUpdated, 
                    this._dataQueryDetail, 
                    this._maxObs ?? default(int), 
                    this._orderAsc, 
                    this._dataProviders, 
                    this._dataflow, 
                    this._dimensionAtObservation, 
                    this._dataQuerySelectionGroup);
            }

            if (this._firstNObs.HasValue)
            {
                return new DataQueryImpl(
                    this._dataStructure, 
                    this._lastUpdated, 
                    this._dataQueryDetail, 
                    this._firstNObs.Value, 
                    this._lastNObs, 
                    this._dataProviders, 
                    this._dataflow, 
                    this._dimensionAtObservation, 
                    this._dataQuerySelections, 
                    this._dateFrom, 
                    this._dateTo);
            }

            if (this._maxObs.HasValue)
            {
                return new DataQueryImpl(
                    this._dataStructure, 
                    this._lastUpdated, 
                    this._dataQueryDetail, 
                    this._maxObs.Value, 
                    this._orderAsc, 
                    this._dataProviders, 
                    this._dataflow, 
                    this._dimensionAtObservation, 
                    this._dataQuerySelections, 
                    this._dateFrom, 
                    this._dateTo);
            }

            return DataQueryImpl.BuildEmptyQuery(this._dataStructure, this._dataflow, this._dataQueryDetail);
        }

        public IDataQueryFluentBuilder Initialize(IDataStructureObject dataStructure, IDataflowObject dataflow)
        {
            this._dataStructure = dataStructure;
            this._dataflow = dataflow;
            return this;
        }

        public IDataQueryFluentBuilder WithDataProviders(ISet<IDataProvider> dataProviders)
        {
            this._dataProviders = dataProviders;
            return this;
        }

        public IDataQueryFluentBuilder WithDataQueryDetail(DataQueryDetail dataQueryDetail)
        {
            if (dataQueryDetail != null)
            {
                this._dataQueryDetail = dataQueryDetail;
            }

            return this;
        }

        public IDataQueryFluentBuilder WithDataQuerySelectionGroup(
            ICollection<IDataQuerySelectionGroup> dataQuerySelectionGroups)
        {
            this._dataQuerySelectionGroup = dataQuerySelectionGroups;
            return this;
        }

        public IDataQueryFluentBuilder WithDataQuerySelections(ISet<IDataQuerySelection> dataQuerySelections)
        {
            this._dataQuerySelections = dataQuerySelections;
            return this;
        }

        public IDataQueryFluentBuilder WithDateFrom(DateTime dateFrom)
        {
            this._dateFrom = dateFrom;
            return this;
        }

        public IDataQueryFluentBuilder WithDateTo(DateTime dateTo)
        {
            this._dateTo = dateTo;
            return this;
        }

        public IDataQueryFluentBuilder WithDimensionAtObservation(string dimensionAtObservation)
        {
            this._dimensionAtObservation = dimensionAtObservation;
            return this;
        }

        public IDataQueryFluentBuilder WithFirstNObs(int firstNObs)
        {
            this._firstNObs = firstNObs;
            return this;
        }

        public IDataQueryFluentBuilder WithLastNObs(int lastNObs)
        {
            this._lastNObs = lastNObs;
            return this;
        }

        public IDataQueryFluentBuilder WithLastUpdated(ISdmxDate lastUpdated)
        {
            this._lastUpdated = lastUpdated;
            return this;
        }

        public IDataQueryFluentBuilder WithMaxObservations(int maxObs)
        {
            this._maxObs = maxObs;
            return this;
        }

        public IDataQueryFluentBuilder WithOrderAsc(bool orderAsc)
        {
            this._orderAsc = orderAsc;
            return this;
        }
    }
}