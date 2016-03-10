// -----------------------------------------------------------------------
// <copyright file="IRestDataQueryManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    ///     Executes the data query, and writes the response to the output stream in the format specified
    /// </summary>
    public interface IRestDataQueryManager
    {
        /// <summary>
        ///     Execute the rest query, write the response out to the output stream based on the data format
        /// </summary>
        /// <param name="dataQuery">
        ///     The data query
        /// </param>
        /// <param name="dataFormat">
        ///     The data format
        /// </param>
        /// <param name="outPutStream">
        ///     The output stream
        /// </param>
        void ExecuteQuery(IRestDataQuery dataQuery, IDataFormat dataFormat, Stream outPutStream);
    }
}