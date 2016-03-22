// -----------------------------------------------------------------------
// <copyright file="QueryBuilderV1.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    using QueryMessageType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.QueryMessageType;

    /// <summary>
    ///     The query bean builder v 1.
    /// </summary>
    public class QueryBuilderV1
    {
        /// <summary>
        ///     Build a <see cref="IStructureReference" /> list from the specified SDMX v1.0 <paramref name="queryMessage" />.
        ///     NOT IMPLEMENTED
        /// </summary>
        /// <param name="queryMessage">
        ///     The query message.
        /// </param>
        /// <returns>
        ///     a <see cref="IStructureReference" /> list from the specified SDMX v1.0 <paramref name="queryMessage" />.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        ///     Not supported.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="queryMessage"/> is <see langword="null" />.</exception>
        public IList<IStructureReference> Build(QueryMessageType queryMessage)
        {
            if (queryMessage == null)
            {
                throw new ArgumentNullException("queryMessage");
            }

            // FUNC build Query from version 1.0 queryMessage
            throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "QueryMessage");
        }
    }
}