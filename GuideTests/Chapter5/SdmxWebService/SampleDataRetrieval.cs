/*
 * Created by SharpDevelop.
 * User: sli
 * Date: 18/4/2013
 * Time: 11:27 μμ
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data;

namespace SdmxWebService
{
    using Chapter3WritingData;

    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;


    /// <summary>
	/// Description of SampleDataRetrieval.
	/// </summary>
	public class SampleDataRetrieval : ISdmxDataRetrievalWithWriter
	{
	    public void GetData(IDataQuery dataQuery, IDataWriterEngine writerEngine) {
			// process query clauses
			// ...
			// write sample response of query results based on Chapter3 data writing
			SampleDataWriter writer = new SampleDataWriter();
			writer.WriteSampleData(dataQuery.DataStructure, dataQuery.Dataflow, writerEngine);
		}
	}
}
