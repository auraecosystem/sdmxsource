// -----------------------------------------------------------------------
// <copyright file="RestAvailableDataQueryParamsV2.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Builder.Common.Availabledata
{

    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    public class RestAvailableDataQueryParamsV2
    {//: CommonAvailableDataQueryParams {

        private readonly IDictionary<string, string> queryParameters;


        /** Retrieval manager of structures in order to get Dataflow and DSD. It is used in Data Query parsing
         * TODO use IMappingStoreCommonSdmxObjectRetriever instead
         * */
        private readonly ISdmxObjectRetrievalManager objectRetrievalManager;

        private readonly string context;
        private readonly string agencyID;
        private readonly string resourceID;
        private readonly string version;
        private readonly string key;
        private readonly string componentIds;

        public RestAvailableDataQueryParamsV2(ISdmxObjectRetrievalManager objectRetrievalManager,
                                              string context,//V2 only
                                              string agencyID,//V2 only
                                              string resourceID,//V2 only
                                              string version,//V2 only
                                              string key,//all versions
                                              string componentIds,//all versions
                                              IDictionary<string, string> queryParameters)
        {
            this.queryParameters = queryParameters;
            this.objectRetrievalManager = objectRetrievalManager;
            this.context = context;
            this.agencyID = agencyID;
            this.resourceID = resourceID;
            this.version = version;
            this.key = key;
            this.componentIds = componentIds;
        }

        public IDictionary<string, string> QueryParameters => this.queryParameters;
        
        public ISdmxObjectRetrievalManager ObjectRetrievalManager => this.objectRetrievalManager;
        
        public string Context => this.context;
        
        public string AgencyID => this.agencyID;
       
        public string ResourceID => this.resourceID;
       
        public string Version => this.version;
      
        public string Key => this.key;
        
        public string ComponentIds => this.componentIds;
        
    }

}