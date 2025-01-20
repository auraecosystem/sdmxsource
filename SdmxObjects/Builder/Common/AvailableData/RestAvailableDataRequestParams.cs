// -----------------------------------------------------------------------
// <copyright file="RestAvailableDataRequestParams.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common;

    /// <summary> 
    /// Used for carrying rest data request parameters 
    /// </summary> 
    public class RestAvailableDataRequestParams
    {

        private readonly RestApiVersion apiVersion;

        //V2 only
        private readonly string context;
        private readonly string agencyID;
        private readonly string resourceID;
        private readonly string version;

        private readonly string componentIds;
        //V1 only
        private readonly string flowRef;
        private readonly string providerRef;

        //Common for V1/V2
        private readonly string key;

        private readonly IDictionary<string, string> queryParameters;

        public RestAvailableDataRequestParams(RestApiVersion apiVersion,
                                              string context,//V2 only
                                              string agencyID,//V2 only
                                              string resourceID,//V2 only
                                              string version,//V2 only

                                              string flowRef,//V1 only
                                              string key,
                                              string providerRef,//V1 only
                                              string componentIds,//all versions

                                              IDictionary<string, string> queryParameters)
        {

            this.apiVersion = apiVersion;
            this.componentIds = componentIds ?? throw new ArgumentNullException(nameof(componentIds));

            if (apiVersion == RestApiVersion.V2)
            {
                this.context = context ?? throw new ArgumentNullException(nameof(context));
                this.agencyID = agencyID ?? throw new ArgumentNullException(nameof(agencyID));
                this.resourceID = resourceID ?? throw new ArgumentNullException(nameof(resourceID));
                this.version = version ?? throw new ArgumentNullException(nameof(version));
                this.flowRef = null;
                this.providerRef = null;
            }
            else
            {
                this.context = null;
                this.agencyID = null;
                this.resourceID = null;
                this.version = null;
                this.flowRef = flowRef ?? throw new ArgumentNullException(nameof(flowRef)); 
                this.providerRef = providerRef ?? throw new ArgumentNullException(nameof(providerRef));
            }

            this.key = key;
            this.queryParameters = queryParameters;
        }

        public static RestAvailableDataRequestParams CreateV1RequestParams(string flowRef, string key, string providerRef, string componentIds, IDictionary<string, string> queryParameters)
        {

            return new RestAvailableDataRequestParams(RestApiVersion.V1, null, null, null, null, flowRef, key, providerRef, componentIds, queryParameters);
        }

        public static RestAvailableDataRequestParams CreateV2RequestParams(string context,
                                                                           string agencyID,
                                                                           string resourceID,
                                                                           string version, string key,
                                                                           string componentIds,
                                                                           IDictionary<string, string> queryParameters)
        {

            return new RestAvailableDataRequestParams(RestApiVersion.V2, context, agencyID, resourceID, version, null, key, null, componentIds, queryParameters);
        }

        public RestApiVersion ApiVersion => apiVersion;

        public string Context => context;

        public string AgencyID => agencyID;

        public string ResourceID => resourceID;

        public string Version => version;

        public string FlowRef => flowRef;

        public string Key => key;

        public string ProviderRef => providerRef;

        public string ComponentIds => componentIds;

        public IDictionary<string, string> QueryParameters => queryParameters;

    }

}