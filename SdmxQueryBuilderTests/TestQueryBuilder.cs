// -----------------------------------------------------------------------
// <copyright file="TestQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2014-04-30
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxQueryBuilderTests.
//     SdmxQueryBuilderTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxQueryBuilderTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxQueryBuilderTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Linq;
using NUnit.Framework.Constraints;

namespace SdmxQueryBuilderTests
{
    using System.Collections.Generic;
    using System.IO;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;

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

                Assert.AreEqual(dataQuery.ToString(), buildDataQuery1[0].ToString());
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
            string request = GetStructureQueryFormat(dataflowRef, version, StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.None);
            Assert.IsNotNull(request);
            Assert.AreEqual(request, expectedResult);

        }

        /// <summary>
        /// Test unit for <see cref="TestRestStructureQueryExpectedResultTest2"/>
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
        /// <param name="structureQueryDetail">
        /// The structure query detail.
        /// </param>
        /// <param name="structureReferenceDetail">
        /// The structure reference detail.
        /// </param>
        [TestCase(null, null, null, "dataflow/all/all/latest/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=all&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.All)]

        [TestCase(null, null, null, "dataflow/all/all/latest/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=children&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Children)]

        [TestCase(null, null, null, "dataflow/all/all/latest/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=none&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Null)]

        [TestCase(null, null, null, "dataflow/all/all/latest/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=parents&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Parents)]

        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=parentsandsiblings&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.ParentsSiblings)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=codelist&detail=allstubs", StructureQueryDetailEnumType.AllStubs, StructureReferenceDetailEnumType.Specific)]
       
        [TestCase(null, null, null, "dataflow/all/all/latest/?references=all&detail=full", StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.All)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=children&detail=full", StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=none&detail=full",  StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=parents&detail=full",  StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=parentsandsiblings&detail=full", StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.ParentsSiblings)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=codelist&detail=full",  StructureQueryDetailEnumType.Full, StructureReferenceDetailEnumType.Specific)]

        [TestCase(null, null, null, "dataflow/all/all/latest/?references=all&detail=full", StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.All)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=children&detail=full", StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=none&detail=full",  StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=parents&detail=full", StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.Parents)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=parentsandsiblings&detail=full", StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.ParentsSiblings)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=codelist&detail=full", StructureQueryDetailEnumType.Null, StructureReferenceDetailEnumType.Specific)]

        [TestCase(null, null, null, "dataflow/all/all/latest/?references=all&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.All)]
        [TestCase(null, null, "1.0", "dataflow/all/all/1.0/?references=children&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase(null, "TEST", null, "dataflow/all/TEST/latest/?references=none&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Null)]
        [TestCase(null, "TEST", "1.0", "dataflow/all/TEST/1.0/?references=parents&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("AGENCY", "TEST", null, "dataflow/AGENCY/TEST/latest/?references=parentsandsiblings&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.ParentsSiblings)]
        [TestCase("AGENCY", "TEST", "1.0", "dataflow/AGENCY/TEST/1.0/?references=codelist&detail=referencestubs", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
       

        public void TestRestStructureQueryExpectedResultTest2(string agency, string id, string version, string expectedResult, StructureQueryDetailEnumType structureQueryDetail, StructureReferenceDetailEnumType structureReferenceDetail)
        {

            var dataflowRef = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
            {
                MaintainableId = id, 
                AgencyId = agency, 
                Version = version, 
            };

            string request = GetStructureQueryFormat(dataflowRef, version, structureQueryDetail, structureReferenceDetail);
            Assert.IsNotNull(request);
            Assert.AreEqual(request, expectedResult);

        }

        [TestCase("AGENCY", "TEST", "1.0", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        public void TestRestStructureQueryStructureReferenceSpecific(string agency, string id, string version,  StructureQueryDetailEnumType structureQueryDetail, StructureReferenceDetailEnumType structureReferenceDetail)
        {

            var dataflowRef = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
            {
                MaintainableId = id, 
                AgencyId = agency, 
                Version = version, 
            };

            bool returnLatest = version == null;
            IRestStructureQuery structureQuery;
            Assert.Throws<SdmxSemmanticException>(() =>  structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(structureQueryDetail), StructureReferenceDetail.GetFromEnum(structureReferenceDetail), null, dataflowRef, returnLatest));

        }

        [TestCase(null, null, "1.0", StructureQueryDetailEnumType.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        public void TestRestStructureQueryIsMaintainable(string agency, string id, string version, StructureQueryDetailEnumType structureQueryDetail, StructureReferenceDetailEnumType structureReferenceDetail)
        {

            var dataflowRef = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
            {
                MaintainableId = id, 
                AgencyId = agency, 
                Version = version, 
            };

            bool returnLatest = version == null;
            IRestStructureQuery structureQuery;
            
            Assert.Throws<SdmxSemmanticException>(() => structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(structureQueryDetail), StructureReferenceDetail.GetFromEnum(structureReferenceDetail), SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code), dataflowRef, returnLatest));
            Assert.Throws<SdmxSemmanticException>(() => structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(structureQueryDetail), StructureReferenceDetail.GetFromEnum(structureReferenceDetail), SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Category), dataflowRef, returnLatest));
            Assert.Throws<SdmxSemmanticException>(() => structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(structureQueryDetail), StructureReferenceDetail.GetFromEnum(structureReferenceDetail), SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension), dataflowRef, returnLatest));

        }

        [TestCase("datastructure/all/all/all")]
        public void TestRestStructureQueryRoundTrip(string restQuery)
        {
            var restStructureQueryCore = new RESTStructureQueryCore(restQuery);
            Assert.NotNull(restStructureQueryCore.StructureReference);
            var manager = new StructureQueryBuilderManager(new RestStructureQueryFactory());
            var buildStructureQuery = manager.BuildStructureQuery(restStructureQueryCore, new RestQueryFormat());
            Assert.NotNull(buildStructureQuery);
            Assert.IsTrue(buildStructureQuery.StartsWith(restQuery));
        }

        [TestCase("conceptscheme/ESTAT/CENSUSHUB_CONCEPTS/1.0/TOPIC+HC+SOME")]
        public void TestRestStructureQueryWithFilter(string restQuery)
        {
            var restStructureQueryCore = new RESTStructureQueryCore(restQuery);
            Assert.That(restStructureQueryCore.SpecificItems.Contains("TOPIC"));
            Assert.That(restStructureQueryCore.SpecificItems.Contains("HC"));
            Assert.That(restStructureQueryCore.SpecificItems.Contains("SOME"));
        }

        [TestCase("conceptscheme/ESTAT/CENSUSHUB_CONCEPTS/1.0/SOME")]
        public void TestRestStructureQueryWithFilterAndOneValue(string restQuery)
        {
            var restStructureQueryCore = new RESTStructureQueryCore(restQuery);
            Assert.That(restStructureQueryCore.SpecificItems.Contains("SOME"));
        }

        [TestCase("ATTR1","A,B+M")]
        public void TestRestV2ComponentFilterParserMultipleValues(string componentName, string queryValue)
        {
            int filterCount = 0;
            var parser = new RESTComponentFilterParserV2();
            var componentFilter = parser.Parse(componentName, queryValue);
            var iterator = componentFilter.StartIterator();
            while (iterator.MoveNext())
            {
                filterCount++;
                var filter = iterator.Current;
                
                Assert.AreEqual(filter.ComponentName, componentName);
                Assert.AreEqual(filter.OperatorType.EnumType, RESTQueryOperatorEnumType.Equals);
                
                Assert.True(filter.Values.Count == 1);
                Assert.AreEqual(filter.Values.Single() , "A");
                
                Assert.True(filter.HasMultipleValues);
                Assert.True(filter.MultipleValues.Count == 1);
                var multipleValue = filter.MultipleValues.Single();
                Assert.True(multipleValue.Count == 2);
                Assert.AreEqual(multipleValue[0], "B");
                Assert.AreEqual(multipleValue[1], "M");
            }
            Assert.True(filterCount == 1);
        }

        [TestCase("TIME_PERIOD","ge:2020-01+le:2020-12")]
        public void TestRestV2ComponentFilterParserMultipleOperators(string componentName, string queryValue)
        {
            int filterCount = 0;
            var parser = new RESTComponentFilterParserV2();
            var componentFilter = parser.Parse(componentName, queryValue, true);
            var iterator = componentFilter.StartIterator();
            while (iterator.MoveNext())
            {
                filterCount++;
                var filter = iterator.Current;
                
                Assert.AreEqual(filter.ComponentName, componentName);
                Assert.True(filter.IsTimeRange);
                Assert.False(filter.HasMultipleValues);

                if (filterCount == 1)
                {
                    Assert.AreEqual(filter.OperatorType.EnumType, RESTQueryOperatorEnumType.GreaterThanOrEqualTo);
                    Assert.Null(filter.LogicalOperator);
                    Assert.True(filter.Values.Count == 1);
                    Assert.AreEqual(filter.Values.Single() , "2020-01");
                }
                else if (filterCount == 2)
                {
                    Assert.AreEqual(filter.OperatorType.EnumType, RESTQueryOperatorEnumType.LessThanOrEqualTo);
                    Assert.AreEqual(filter.LogicalOperator, 0);
                    Assert.True(filter.Values.Count == 1);
                    Assert.AreEqual(filter.Values.Single() , "2020-12");
                }
            }
            Assert.True(filterCount == 2);
        }

        private string  GetStructureQueryFormat(IStructureReference dataflowRef, string version, StructureQueryDetailEnumType structureQueryDetail, StructureReferenceDetailEnumType structureReference )
        {
            IStructureQueryFormat<string> structureQueryFormat = new RestQueryFormat();
            IStructureQueryFactory factory = new RestStructureQueryFactory();
            IStructureQueryBuilderManager structureQueryBuilderManager = new StructureQueryBuilderManager(factory);
            bool returnLatest = version == null;
            SdmxStructureType specificStructureReference = structureReference == StructureReferenceDetailEnumType.Specific? SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList) : null;
            IRestStructureQuery structureQuery = new RESTStructureQueryCore(StructureQueryDetail.GetFromEnum(structureQueryDetail), StructureReferenceDetail.GetFromEnum(structureReference), specificStructureReference, dataflowRef, returnLatest);
            string request = structureQueryBuilderManager.BuildStructureQuery(structureQuery, structureQueryFormat);
            return request;
        }
    }
}
