// -----------------------------------------------------------------------
// <copyright file="RestDataQueryParams.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Builder.Common.Data
{

    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    public class RestDataQueryParams : ICommonDataQueryParams
    {

        /** Retrieval manager of structures in order to get Dataflow and DSD. It is used in Data Query parsing */
        private ISdmxObjectRetrievalManager objectRetrievalManager;

        private readonly DataType dataType;

        private readonly RESTDataQueryCoreV2 request;

        private readonly bool applyContentConstraints;


        public RestDataQueryParams(RESTDataQueryCoreV2 request, ISdmxObjectRetrievalManager objectRetrievalManager, DataType dataType, bool applyContentConstraints)
        {
            this.request = request;
            this.objectRetrievalManager = objectRetrievalManager;
            this.dataType = dataType;
            this.applyContentConstraints = applyContentConstraints;
        }

        public ISdmxObjectRetrievalManager ObjectRetrievalManager => objectRetrievalManager;

        public DataType DataType => dataType;

        public RESTDataQueryCoreV2 Request => request;

        public bool IsApplyContentConstraints => applyContentConstraints;

    }

}