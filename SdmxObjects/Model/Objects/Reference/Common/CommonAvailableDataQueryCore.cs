// -----------------------------------------------------------------------
// <copyright file="CommonAvailableDataQueryCore.cs" company="EUROSTAT">
//   Date Created : 2025-01-09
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
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Reference.Common
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    public class CommonAvailableDataQueryCore :  IRestAvailabilityQuery
    {

        private readonly SdmxStructureType context;

        private readonly IDataStructureObject dataStructure;

        private readonly IDataflowObject dataflow;

        private readonly ISdmxDate updatedAfter;

        private readonly ISdmxDate startPeriod;

        private readonly ISdmxDate endPeriod;

        /// <summary> 
        /// Reference value, can be null which means none, ANY which means all and one of SDMX_STRUCTURE_TYPE's DSD, CODE_LIST, DATAFLOW or CONCEPT_SCHEME values 
        /// </summary> 
        private SdmxStructureType specificStructure;

        private AvailableConstraintQueryMode mode;

        private IList<string> componentIds;

        private readonly IProvisionAgreementObject provisionAgreement;

        private readonly IList<ISet<string>> selectionsFromKey;


        private readonly IList<ComponentFilter> componentFilters;
        private IList<ICommonTimePeriodFilter> timeFilters;
        /*    //@Override
            public SdmxStructureEnumType GetContext() {
                return null;
            }*/

        public IList<ComponentFilter> ComponentFilters => componentFilters;

        public IList<ICommonTimePeriodFilter> TimeFilters => timeFilters;

        public string RestQuery => null;

        //TODO put in interface or use context ?
        public IDataflowObject DataFlow => dataflow;
        public IDataStructureObject DataStructure => dataStructure;

        //TODO temporary use this for getting dataflow reference for v2 queries     
        public IStructureReference FlowRef => dataflow.AsReference;

        public IStructureReference ProviderRef => null;

        public ISdmxDate StartPeriod => startPeriod;

        public ISdmxDate EndPeriod => endPeriod;

        public ISdmxDate UpdatedAfter => updatedAfter;

        public IList<ISet<string>> QueryList => selectionsFromKey;

        public SdmxStructureType SpecificStructureReference => specificStructure;

        public IList<string> ComponentIds => componentIds;

        public AvailableConstraintQueryMode Mode => mode;

        public IObjectQueryMetadata QueryMetadata { get; }

        public SdmxStructureType Context => context;
        public IStructureReferenceIterator StartFlowRefIterator()
        {
            throw new NotImplementedException();
        }

        private CommonAvailableDataQueryCore(CommonAvailableDataQueryBuilder builder)
        {

            this.context = builder.context;
            this.dataStructure = builder.dataStructure;
            this.dataflow = builder.dataflow;
            this.startPeriod = builder.startPeriod;
            this.endPeriod = builder.endPeriod;
            this.updatedAfter = builder.updatedAfter;
            this.specificStructure = builder.specificStructure;
            this.mode = builder.mode;
            this.provisionAgreement = builder.provisionAgreement;
            this.componentIds = builder.componentIds;
            this.selectionsFromKey = builder.selectionsFromKey;
            this.componentFilters = builder.componentFilters;
            this.timeFilters = builder.timeFilters;
        }

        /// <summary> 
        /// Used for creating an instance of CommonDataQueryImpl 
        /// </summary> 
        public class CommonAvailableDataQueryBuilder
        {

            internal SdmxStructureType context;

            internal readonly IDataStructureObject dataStructure;

            internal readonly IDataflowObject dataflow;

            internal IList<ICommonTimePeriodFilter> timeFilters = [];

            internal ISdmxDate startPeriod;

            internal ISdmxDate endPeriod;

            internal ISdmxDate updatedAfter;

            /// <summary> 
            /// Reference value, can be null which means none, ANY which means all and one of SDMX_STRUCTURE_TYPE's DSD, CODE_LIST, DATAFLOW or CONCEPT_SCHEME values 
            /// </summary> 
            internal SdmxStructureType specificStructure;

            internal AvailableConstraintQueryMode mode;

            internal IProvisionAgreementObject provisionAgreement;

            internal IList<ComponentFilter> componentFilters = [];

            internal IList<string> componentIds = [];

            internal IList<ISet<string>> selectionsFromKey = [];

            /// <summary> 
            /// Constructor with required parameters. Use the builder methods for adding the rest of values 
            /// </summary>
            /// <param name=" dataStructure"> the dataStructure 
            /// </param>
            /// <param name=" dataflow"> the dataflow 
            /// </param> 
            public CommonAvailableDataQueryBuilder(IDataStructureObject dataStructure, IDataflowObject dataflow)
            {
                this.dataStructure = dataStructure ?? throw new ArgumentNullException(nameof(dataStructure));
                this.dataflow = dataflow ?? throw new ArgumentNullException(nameof(dataflow));
            }

            public CommonAvailableDataQueryBuilder StartPeriod(ISdmxDate startPeriod)
            {
                this.startPeriod = startPeriod;
                return this;
            }

            public CommonAvailableDataQueryBuilder EndPeriod(ISdmxDate endPeriod)
            {
                this.endPeriod = endPeriod;
                return this;
            }

            public CommonAvailableDataQueryBuilder UpdatedAfter(ISdmxDate updatedAfter)
            {
                this.updatedAfter = updatedAfter;
                return this;
            }

            public CommonAvailableDataQueryBuilder References(SdmxStructureType referencesStructure)
            {
                this.specificStructure = referencesStructure;
                return this;
            }

            public CommonAvailableDataQueryBuilder Mode(AvailableConstraintQueryMode mode)
            {
                this.mode = mode;
                return this;
            }

            public CommonAvailableDataQueryBuilder ProvisionAgreement(IProvisionAgreementObject provisionAgreement)
            {
                this.provisionAgreement = provisionAgreement;
                return this;
            }

            public CommonAvailableDataQueryBuilder ComponentIds(IList<string> componentIds)
            {
                this.componentIds = componentIds;
                return this;
            }

            public CommonAvailableDataQueryBuilder SelectionsFromKey(IList<ISet<string>> selectionsFromKey)
            {
                this.selectionsFromKey = selectionsFromKey;
                return this;
            }

            public CommonAvailableDataQueryBuilder ComponentFilters(IList<ComponentFilter> componentFilters)
            {
                this.componentFilters = componentFilters;
                return this;
            }

            public CommonAvailableDataQueryBuilder Context(SdmxStructureType context)
            {
                this.context = context;
                return this;
            }

            public IRestAvailabilityQuery Build()
            {
                IRestAvailabilityQuery commonDataQuery = new CommonAvailableDataQueryCore(this);

                //validate the constructed instance
                ValidateCommonDataQuery(commonDataQuery, dataStructure);

                return commonDataQuery;
            }

            private static void ValidateCommonDataQuery(IRestAvailabilityQuery commonDataQuery, IDataStructureObject dsd)
            {
                // Validate queried components
                ValidateQueryComponents(commonDataQuery, dsd);

                // other validations
            }

            /// <summary> 
            /// Validates that the queried components (e.g. dimension/attributes) exist on the data structure 
            /// </summary> 
            private static void ValidateQueryComponents(IRestAvailabilityQuery commonDataQuery, IDataStructureObject dsd)
            {
                foreach (string currentComponetId in commonDataQuery.ComponentIds)
                {
                    if (dsd.GetComponent(currentComponetId) == null)
                    {
                        throw new SdmxSemmanticException("Data Structure '" + dsd.Urn + "' does not contain component with id: " + currentComponetId);
                    }
                }
            }

            public void SetTimeFilters(IList<ICommonTimePeriodFilter> timeFilters)
            {
                this.timeFilters = timeFilters;
            }
        }
       
    }

}