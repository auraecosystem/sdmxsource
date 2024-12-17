// -----------------------------------------------------------------------
// <copyright file="RestDataQueryWriterFactoryV2.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory
{
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Querybuilder.Builder;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;
    public class RestDataQueryWriterFactoryV2 : IDataQueryWriterFactory
    {
        /// <summary>
        ///  Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null  will be returned
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="format">The format with the writer</param>
        /// <returns>
        ///  DataQueryWriter is this factory knows how to build this query format, or null if it doesn't
        /// </returns>
        public IDataQueryWriter<T> GetDataQueryWriter<T>(IDataQueryWithWriterFormat<T> format) 
        {
            if (format is RestV2QueryWithWriterFormat)
            {
                return (IDataQueryWriter<T>)new RestDataQueryWriterV2(((RestV2QueryWithWriterFormat)format).GetWriter());
            }

            return null;
        }
    }
}
