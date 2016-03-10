// -----------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalWithCrossWriter.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Manager
{
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.DataParser.Engine;

    /// <summary>
    ///     The SDMX Data Retrieval interface for writing the output to <c>SDMX v2.0</c> CrossSectional Datasets.
    /// </summary>
    public interface ISdmxDataRetrievalWithCrossWriter
    {
        /// <summary>
        ///     Retrieves data requested in <paramref name="dataQuery" /> and write it to <paramref name="dataWriter" />
        /// </summary>
        /// <param name="dataQuery">
        ///     The data query.
        /// </param>
        /// <param name="dataWriter">
        ///     The data writer.
        /// </param>
        void GetData(IDataQuery dataQuery, ICrossSectionalWriterEngine dataWriter);
    }
}