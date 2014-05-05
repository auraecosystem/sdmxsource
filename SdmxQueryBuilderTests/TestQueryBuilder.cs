// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestQueryBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The test query builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace SdmxQueryBuilderTests
{
    using NUnit.Framework;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;
    using System.IO;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary> Test unit class for <see cref="TestQueryBuilder"/> </summary>
    [TestFixture]
    public class TestQueryBuilder
    {

        /// <summary>
        /// Test unit for <see cref="TestDownload"/>
        /// </summary>
        /// <param name="dsd">
        /// The dsd.
        /// </param>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="query">
        /// The query.
        /// </param>
        [TestCase("tests/v20/ESTAT+STS+2.0.xml", "tests/v20/dataflows.xml", "tests/v20/query.xml")]
        public void TestDownload(string dsd, string dataflow, string query)
        {

            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects objects = new SdmxObjectsImpl();
            using (IReadableDataLocation location = new FileReadableDataLocation(dsd))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(dataflow))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            ISdmxObjectRetrievalManager retrievalManager = new InMemoryRetrievalManager(objects);
            IList<IDataQuery> buildDataQuery;
            IDataQueryParseManager parseManager = new DataQueryParseManager(SdmxSchemaEnumType.VersionTwo);
            using (IReadableDataLocation readable = new FileReadableDataLocation(query))
            {
                // call BuildDataQuery to process the query.xml and get a list of IDataQuery
                buildDataQuery = parseManager.BuildDataQuery(readable, retrievalManager);
            }
            IList<IDataQuery> buildDataQuery1;
            foreach (var dataQuery in buildDataQuery)
            {
                IDataQueryBuilderManager dataQueryBuilderManager = new DataQueryBuilderManager(new DataQueryFactory());
                var xdoc = dataQueryBuilderManager.BuildDataQuery(dataQuery, new QueryMessageV2Format());
                Assert.IsNotNull(xdoc);
                MemoryStream xmlStream = new MemoryStream();
                xdoc.Save(xmlStream);
                using (IReadableDataLocation readable = new MemoryReadableLocation(xmlStream.ToArray()))
                {
                    // call BuildDataQuery to process the xmlStream and get a list of IDataQuery
                    buildDataQuery1 = parseManager.BuildDataQuery(readable, retrievalManager);
                }
                Assert.AreEqual(dataQuery.ToString(),buildDataQuery1[0].ToString());
                xmlStream.Flush();
            }

        }

        /// <summary>
        /// Test unit for <see cref="TestRestQueryFormat"/>
        /// </summary>
        /// <param name="dsd">
        /// The dsd.
        /// </param>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="query">
        /// The query.
        /// </param>
        [TestCase("tests/v20/ESTAT+STS+2.0.xml", "tests/v20/dataflows.xml", "tests/v20/query.xml")]
        public void TestRestQueryFormat(string dsd, string dataflow, string query)
        {

            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects objects = new SdmxObjectsImpl();
            using (IReadableDataLocation location = new FileReadableDataLocation(dsd))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(dataflow))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            ISdmxObjectRetrievalManager retrievalManager = new InMemoryRetrievalManager(objects);
            IList<IDataQuery> buildDataQuery;
            IDataQueryParseManager parseManager = new DataQueryParseManager(SdmxSchemaEnumType.VersionTwo);
            using (IReadableDataLocation readable = new FileReadableDataLocation(query))
            {
                // call BuildDataQuery to process the query.xml and get a list of IDataQuery
                buildDataQuery = parseManager.BuildDataQuery(readable, retrievalManager);
            }
            IDataQueryFormat<string> structureQueryFormat = new RestQueryFormat();
            IDataQueryFactory dataQueryFactory = new DataQueryFactory();
            foreach (var dataQuery in buildDataQuery)
            {
                IDataQueryBuilderManager dataQueryBuilderManager = new DataQueryBuilderManager(dataQueryFactory);
                string request = dataQueryBuilderManager.BuildDataQuery(dataQuery, structureQueryFormat);
                Assert.IsNotNull(request);
            }

        }


        /// <summary>
        /// Test unit for <see cref="TestRestStructureQuery"/>
        /// </summary>
        /// <param name="agency">
        /// The agency.
        /// </param>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="version">
        /// The version.
        /// </param>
        /// <param name="expectedResult">
        /// The expected result.
        /// </param>
        [TestCase(null, null, null, "dataflow/all/all/latest/?references=none&detail=full")]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=none&detail=full")]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=none&detail=full")]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=none&detail=full")]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=none&detail=full")]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=none&detail=full")]
        [TestCase("AGENCY", "TST", "2.0", "dataflow/AGENCY/TST/2.0/?references=none&detail=full")]
        [TestCase("AGNCY", "TEST", "2.0", "dataflow/AGNCY/TEST/2.0/?references=none&detail=full")]
        [TestCase("AGENCY", "TEST", "2.0", "dataflow/AGENCY/TEST/2.0/?references=none&detail=full")]
        public void TestRestStructureQuery(string agency, string id, string version, string expectedResult)
        {

            var dataflowRef = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
            {
                MaintainableId = id,
                AgencyId = agency,
                Version =version,
            };
            string request = GetStructureQueryFormat(dataflowRef, version);
            Assert.IsNotNull(request);
            Assert.AreEqual(request, expectedResult);
            
        }

        private string  GetStructureQueryFormat(IStructureReference dataflowRef, string version)
        {
            IStructureQueryFormat<string> structureQueryFormat = new RestQueryFormat();
            IStructureQueryFactory factory = new RestStructureQueryFactory();
            IStructureQueryBuilderManager structureQueryBuilderManager = new StructureQueryBuilderManager(factory);
            bool returnLatest = version == null;
            IRestStructureQuery structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Full), StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None), null, dataflowRef, returnLatest);
            string request = structureQueryBuilderManager.BuildStructureQuery(structureQuery, structureQueryFormat);
            return request;
        }
    }
}
