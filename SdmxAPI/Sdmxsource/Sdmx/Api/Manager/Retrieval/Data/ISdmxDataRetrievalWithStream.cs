// -----------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalWithStream.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    /// <summary>
    /// The SdmxDataRetrievalWithStream is capable of executing a DataQuery and writing the response to
    /// the OutputStream in the requested response format.
    /// </summary>
    public interface ISdmxDataRetrievalWithStream
    {
        void GetData(IDataQuery dataQuery, IDataFormat responseFormat, Stream outputStream);
    }
}
