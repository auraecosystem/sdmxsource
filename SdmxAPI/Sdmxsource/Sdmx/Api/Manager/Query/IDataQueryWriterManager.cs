// -----------------------------------------------------------------------
// <copyright file="IDataQueryWriterManager.cs" company="EUROSTAT">
//   Date Created : 2024-11-29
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
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Format;

namespace Org.Sdmxsource.Sdmx.Api.Manager.Query
{
    public interface IDataQueryWriterManager
    {
        /// <summary>
        ///  Builds a structure query in the requested format
        /// </summary>
        /// <typeparam name="T"> The type of writer to use. E.g. a StringBuilder or URL Builder for REST and XMLStreamWriter for SOAP</typeparam>
        /// <param name="dataQuery"></param>
        /// <param name="dataQueryWithWriterFormat"></param>
        void WriteDataQuery<T>(ICommonDataQuery dataQuery, IDataQueryWithWriterFormat<T> dataQueryWithWriterFormat);
    }
}
