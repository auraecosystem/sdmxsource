// -----------------------------------------------------------------------
// <copyright file="RestDataRequestParams.cs" company="EUROSTAT">
//   Date Created : 2024-12-02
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Linq;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary> 
    /// Used for carrying rest data request parameters 
    /// </summary> 
    public class RestDataRequestParams
    {

        private readonly RestApiVersion _apiVersion;

        //V2 only
        private readonly string _context;
        private readonly string _agencyID;
        private readonly string _resourceID;
        private readonly string _version;
        //V1 only
        private readonly string _flowRef;
        private readonly string _providerRef;

        //Common for V1/V2
        private readonly string _key;

        private readonly IDictionary<string, string> _queryParameters;

        public RestDataRequestParams(RestApiVersion apiVersion,
                                     string context,//V2 only
                                     string agencyID,//V2 only
                                     string resourceID,//V2 only
                                     string version,//V2 only

                                     string flowRef,//V1 only
                                     string key,
                                     string providerRef,//V1 only
                                     IDictionary<string, string> queryParameters)
        {

            this._apiVersion = apiVersion;
            if (apiVersion == RestApiVersion.V2)
            {
                this._context = context ?? throw new ArgumentNullException(nameof(context));
                this._agencyID = agencyID ?? throw new ArgumentNullException(nameof(agencyID));
                this._resourceID = resourceID ?? throw new ArgumentNullException(nameof(resourceID));
                this._version = version ?? throw new ArgumentNullException(nameof(version));
                this._flowRef = null;
                this._providerRef = null;
            }
            else
            {
                this._context = null;
                this._agencyID = null;
                this._resourceID = null;
                this._version = null;
                this._flowRef = flowRef ?? throw new ArgumentNullException(nameof(flowRef));
                this._providerRef = providerRef ?? throw new ArgumentNullException(nameof(providerRef));
            }

            this._key = key;
            this._queryParameters = queryParameters;
        }

        public static RestDataRequestParams CreateV1RequestParams(string flowRef, string key, string providerRef, IDictionary<string, string> queryParameters)
        {

            return new RestDataRequestParams(RestApiVersion.V1, null, null, null, null, flowRef, key, providerRef, queryParameters);
        }

        public static RestDataRequestParams CreateV2RequestParams(string context,
                                                                  string agencyID,
                                                                  string resourceID,
                                                                  string version, string key, IDictionary<string, string> queryParameters)
        {

            return new RestDataRequestParams(RestApiVersion.V2, context, agencyID, resourceID, version, null, key, null, queryParameters);
        }

        public static RestDataRequestParams CreateV2RequestParams(string url)
        {
            return GetRESTRequestParams(url, RestApiVersion.V2);
        }

        public RestApiVersion ApiVersion => _apiVersion;

        public string Context => _context;
        
        public string AgencyID => _agencyID;
       
        public string ResourceID => _resourceID;    

        public string Version => _version;
       
        public string FlowRef => _flowRef;
      
        public string Key => _key;       

        public string ProviderRef => _providerRef;
        
        public IDictionary<string, string> QueryParameters => _queryParameters;
        
        protected static RestDataRequestParams GetRESTRequestParams(string query, RestApiVersion restApiVersion)
        {
            if (!query.ToLower().StartsWith("data/"))
            {
                throw new SdmxSemmanticException("Expecting Rest Query for Data to start with 'data/'");
            }
            string[] split = query.Split('?');

            string[] queryPrefix = split[0].Split('/').Where(x => !string.IsNullOrEmpty(x)).ToArray();
            if (queryPrefix.Length < 2)
            {
                throw new SdmxSemmanticException("Missing context'");
            }

            string context = queryPrefix[1];
            string agencyId = queryPrefix.Length >= 3 ? queryPrefix[2] : "*";
            string id = queryPrefix.Length >= 4 ? queryPrefix[3] : "*";
            string version = queryPrefix.Length >= 5 ? queryPrefix[4] : "+";
            string key = queryPrefix.Length >= 6 ? queryPrefix[5] : "*";

            IDictionary<string, string> queryParameters = split.Length > 1 ? GetQueryParameters(split[1]) : ImmutableDictionary<string, string>.Empty;
            return new RestDataRequestParams(restApiVersion, context, agencyId, id, version, null, key, null, queryParameters);
        }

        private static IDictionary<string, string> GetQueryParameters(string splitUrl)
        {
            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            string[] queryPostFix = splitUrl.Split('&');

            foreach (string postFix in queryPostFix)
            {
                string[] param = postFix.Split('=');
                if (param.Length != 2)
                {
                    throw new SdmxSemmanticException("Missing equals '=' in query parameters '" + postFix + "'");
                }

                queryParameters.Put(param[0], param[1]);
            }
            return queryParameters;
        }

    }

}