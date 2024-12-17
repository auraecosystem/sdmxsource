// -----------------------------------------------------------------------
// <copyright file="RestAbstractCommonStructureQueryBuilder.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager
{
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///  Checks each <see cref="IDataQueryWriterFactory"/> registered to the Spring beans framework asking each one in turn to
    ///  obtain a query writer.  The first  <see cref="IDataQueryWriterFactory"/> to respond with a not null value, will be used.
    /// </summary>
    public class DataQueryWriterManager : IDataQueryWriterManager
    {
        private readonly IDataQueryWriterFactory [] _writerFactories;
        public DataQueryWriterManager(params IDataQueryWriterFactory[] writerFactories)
        {
            this._writerFactories = ObjectUtil.ValidArray(writerFactories)
                                             ? writerFactories
                                             : new IDataQueryWriterFactory[] { new RestDataQueryWriterFactoryV2() };
        }

        public void WriteDataQuery<T>(ICommonDataQuery dataQuery, IDataQueryWithWriterFormat<T> dataQueryWithWriterFormat)
        {
            foreach (var writerFactory in this._writerFactories)
            {
                var dataQueryWriter = writerFactory.GetDataQueryWriter(dataQueryWithWriterFormat);
                if (dataQueryWriter != null)
                {
                    dataQueryWriter.WriteDataQuery(dataQuery);
                }
            }          
        }
    }
}
