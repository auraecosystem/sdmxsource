// -----------------------------------------------------------------------
// <copyright file="RestDataQueryParams.cs" company="EUROSTAT">
//   Date Created : 2014-06-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParser.
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using Org.Sdmxsource.Sdmx.Api.Builder.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common
{
    /// <summary>
    ///     Retrieval manager of structures in order to get Dataflow and DSD. It is used in Data Query parsing.
    /// </summary>
    public class RestDataQueryParams : ICommonDataQueryParams
    {
        /// <summary>
        ///     The ISdmxObjectRetrievalManager
        /// </summary>
        private ISdmxObjectRetrievalManager _sdmxObjectRetrievalManager;


        /// <summary>
        ///     The _datatype
        /// </summary>
        private readonly DataType _datatype;


        /// <summary>
        ///     The _request
        /// </summary>
        private readonly ExtendedRESTDataQueryImpl _request;


        /// <summary>
        ///     Boolean for applying ContentConstraints
        /// </summary>
        private readonly Boolean _applyContentConstraints;


        /// <summary>
        ///     Get the SdmxObjectRetrievalManager
        /// </summary>
        public ISdmxObjectRetrievalManager GetSdmxObjectRetrievalManager
        {
            get
            {
                return this._sdmxObjectRetrievalManager;
            }
        }


        /// <summary>
        ///     Get the DataType
        /// </summary>
        public DataType GetDataType
        {
            get
            {
                return this._datatype;
            }
        }


        /// <summary>
        ///     Get the Request for the Extended REST DataQueryImpl
        /// </summary>
        public ExtendedRESTDataQueryImpl GetRequest
        {
            get
            {
                return this._request;
            }
        }


        /// <summary>
        ///    TODO add comments.
        /// </summary>
        public Boolean IsApplyContentConstraints
        {
            get
            {
                return this._applyContentConstraints;
            }
        }


        /// <summary>
        ///    TODO add comments.
        /// </summary>
        public RestDataQueryParams(ExtendedRESTDataQueryImpl request, ISdmxObjectRetrievalManager retrievalManager, DataType dataType, Boolean applyContentConstraints)
        {
            this._request = request;
            this._sdmxObjectRetrievalManager = retrievalManager;
            this._datatype = dataType;
            this._applyContentConstraints = applyContentConstraints;
        }


    }
}