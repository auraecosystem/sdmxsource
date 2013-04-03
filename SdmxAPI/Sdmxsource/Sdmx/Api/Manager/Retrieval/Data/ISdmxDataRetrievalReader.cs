// -----------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalReader.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    /// <summary>
    /// The SdmxDataRetrievalWithStream is capable of executing a data query, returning a DataReaderEngine with the result
    /// </summary>
    public interface ISdmxDataRetrievalReader
    {
        /// <summary>
        /// Queries for data and returns a DataReaderEngine to read the data
        /// </summary>
        /// <param name="dataQuery"></param>
        /// <returns></returns>
        IDataReaderEngine GetData(IDataQuery dataQuery);
    }
}
