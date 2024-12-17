// -----------------------------------------------------------------------
// <copyright file="IDataQueryWriter.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.Api.Builder.Common
{
    /// <summary> 
    /// Responsible for building a Data Query that can be used to query services external to the 
    /// SdmxSource framework 
    /// 
    /// </summary> 
    public interface IDataQueryWriter<out T>
    {

        /// <summary> 
        /// Write the given structure query to the given format. 
        /// 
        /// </summary>
        /// <param name=" query"> The Common structure query 
        /// </param> 
        T WriteDataQuery(ICommonDataQuery query);
    }

}