// -----------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalWithStream.cs" company="EUROSTAT">
//   Date Created : 2013-04-03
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

using System.Threading.Tasks;

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    /// <summary>
    ///     The SdmxDataRetrievalWithStream is capable of executing a DataQuery and writing the response to
    ///     the OutputStream in the requested response format.
    /// </summary>
    public interface ISdmxDataRetrievalWithStream
    {
        /// <summary>
        ///     Gets the data.
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="responseFormat">The response format.</param>
        /// <param name="outputStream">The output stream.</param>
        void GetData(IDataQuery dataQuery, IDataFormat responseFormat, Stream outputStream);

        /// <summary>
        ///     Gets the data asynchronous.
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="responseFormat">The response format.</param>
        /// <param name="outputStream">The output stream.</param>
        Task GetDataAsync(IDataQuery dataQuery, IDataFormat responseFormat, Stream outputStream);
    }
}