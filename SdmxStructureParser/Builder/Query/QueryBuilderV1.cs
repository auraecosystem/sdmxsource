// -----------------------------------------------------------------------
// <copyright file="QueryBuilderV1.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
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
        /// <exception cref="UnsupportedException">
        ///     Not supported.
        /// </exception>
        public IList<IStructureReference> Build(QueryMessageType queryMessage)
        {
            // FUNC build Query from version 1.0 queryMessage
            throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "QueryMessage");
        }
    }
}