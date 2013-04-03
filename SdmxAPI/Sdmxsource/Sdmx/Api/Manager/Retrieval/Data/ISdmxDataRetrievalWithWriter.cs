// -----------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalWithWriter.cs" company="Microsoft">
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
    /// The SdmxDataRetrievalWithWrtier is capable of executing a DataQuery and writing the response to
    /// the DataWriterEngine.
    /// This SdmxDataRetrievalWithWrtier does not need to concern itself with the response format -
    /// as this is handled by the DataWriterEngine
    /// </summary>
    public interface ISdmxDataRetrievalWithWriter
    {
        void GetData(IDataQuery dataQuery, IDataWriterEngine dataWriter);
    }
}
