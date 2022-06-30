// -----------------------------------------------------------------------
// <copyright file="SoapDataQueryParams.cs" company="EUROSTAT">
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


using Org.Sdmxsource.Sdmx.Api.Builder.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using System.IO;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common
{
    /// <summary>
    ///   Retrieval manager of structures in order to get Dataflow and DSD. It is used in Data Query parsing
    /// </summary>
    public class SoapDataQueryParams : ICommonDataQueryParams
    {
        /// <summary>
        ///     The Stream
        /// </summary>
        private readonly Stream _request;

        /// <summary>
        ///     The SdmxObjec RetrievalManager
        /// </summary>
        private ISdmxObjectRetrievalManager _sdmxObjectRetrievalManager;

        /// <summary>
        ///     The _datatype
        /// </summary>
        private readonly DataType _datatype;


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
        ///     Get the request
        /// </summary>
        public Stream GetRequest
        {
            get
            {
                return this._request;
            }
        }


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
        ///     TODO add comments TOFINISH
        /// </summary>
        public SoapDataQueryParams(Stream request, ISdmxObjectRetrievalManager retrievalManager, DataType dataType)
        {
            this._request = request != null ? request : null;
            this._sdmxObjectRetrievalManager = retrievalManager != null ? retrievalManager : null;
            this._datatype = dataType != null ? dataType : null;
        }

    }
}
