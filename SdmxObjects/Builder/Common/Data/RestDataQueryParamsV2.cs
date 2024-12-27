// -----------------------------------------------------------------------
// <copyright file="RestDataQueryParamsV2.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    public class RestDataQueryParamsV2 : ICommonDataQueryParams
    {

        private readonly RestDataRequestParams queryParameters;

        /** Retrieval manager of structures in order to get Dataflow and DSD. It is used in Data Query parsing
         * TODO use IMappingStoreCommonSdmxObjectRetriever instead
         * */
        private readonly ISdmxObjectRetrievalManager objectRetrievalManager;

        private readonly DataType dataType;

        private readonly bool applyContentConstraints;


        public RestDataQueryParamsV2(RestDataRequestParams queryParameters, ISdmxObjectRetrievalManager objectRetrievalManager, DataType dataType, bool applyContentConstraints)
        {
            this.queryParameters = queryParameters;
            this.objectRetrievalManager = objectRetrievalManager;
            this.dataType = dataType;
            this.applyContentConstraints = applyContentConstraints;
        }

        public RestDataRequestParams QueryParameters => this.queryParameters;

        public ISdmxObjectRetrievalManager IgetObjectRetrievalManager => this.objectRetrievalManager;

        public DataType DataType => this.dataType;

        public bool IsApplyContentConstraints => this.applyContentConstraints;

    }

}