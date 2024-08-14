using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using static Org.Sdmxsource.Sdmx.Util.Extension.ReadableDataLocationExtension;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class DataQueryV2ImplTests
    {
        private readonly IStructureParsingManager _structureParsingManager = new StructureParsingManager();

        [TestCase("tests/v21/Structure/MultipleStructures.xml")]
        public void ShouldCreateQueryWithOneSetOfStructures(string filePath)
        {
            ISdmxObjects sdmxObjects = GetSdmxObjects(filePath);
            var retrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var queryString = new List<string> { "data", "dataflow", "OECD", "OBS_TYPE_DF_STRING", "11.0", "ITF.*.*.*.*.*.*.*.*" };
            var rest = new RESTDataQueryCoreV2(queryString, new Dictionary<string, string>());
            var dataQuery = new DataQueryV2Impl(rest, retrievalManager);
            Assert.IsNotNull(dataQuery.Dataflow);
            Assert.IsNotNull(dataQuery.DataStructure);
        }


        [TestCase("tests/v21/Structure/MultipleStructures.xml")]
        public void ShouldCreateQueryWithMultipleSetsOfStructures(string filePath)
        {
            ISdmxObjects sdmxObjects = GetSdmxObjects(filePath);
            var retrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var queryString = new List<string> { "data", "dataflow", "OECD", "*", "11.0", "ITF.*.*.*.*.*.*.*.*" };
            var rest = new RESTDataQueryCoreV2(queryString, new Dictionary<string, string>());
            var dataQuery = new DataQueryV2Impl(rest, retrievalManager);
            var iterator = dataQuery.StartIterator();
            var dataflowSet = new HashSet<IStructureReference>();
            while (iterator.MoveNext())
            {
                Assert.IsNotNull(dataQuery.Dataflow);
                Assert.IsNotNull(dataQuery.DataStructure);
                dataflowSet.Add(dataQuery.Dataflow.AsReference);
            }

            Assert.AreEqual(40, dataflowSet.Count);
        }

        [TestCase("tests/v21/Structure/MultipleStructures.xml")]
        public void ShouldCreateQueryWithMultipleSetsOfStructuresWithCommaSeperator(string filePath)
        {
            ISdmxObjects sdmxObjects = GetSdmxObjects(filePath);
            var retrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var queryString = new List<string> { "data", "dataflow", "OECD", "OBS_TYPE_DF_ALPHA,OBS_TYPE_DF_ALPHANUMERIC", "11.0", "ITF.*.*.*.*.*.*.*.*" };
            var rest = new RESTDataQueryCoreV2(queryString, new Dictionary<string, string>());
            var dataQuery = new DataQueryV2Impl(rest, retrievalManager);
            var iterator = dataQuery.StartIterator();
            var dataflowSet = new HashSet<IStructureReference>();
            while (iterator.MoveNext())
            {
                Assert.IsNotNull(dataQuery.Dataflow);
                Assert.IsNotNull(dataQuery.DataStructure);
                dataflowSet.Add(dataQuery.Dataflow.AsReference);
            }

            Assert.AreEqual(2, dataflowSet.Count);
            Assert.IsTrue(dataflowSet.First().HasAgencyId() || dataflowSet.First().HasVersion() ||
                          dataflowSet.First().HasMaintainableId());
        }

        [TestCase("tests/v21/Structure/MultipleStructures.xml")]
        public void ShouldCreateQueryWithMultipleSetsOfStructuresWithCommaSeperatorWithGeneric(string filePath)
        {
            ISdmxObjects sdmxObjects = GetSdmxObjects(filePath);
            var retrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var queryString = new List<string> { "data", "dataflow", "OECD", "OBS_TYPE_DF_ALPHA,OBS_TYPE_DF_ALPHANUMERIC", "*", "ITF.*.*.*.*.*.*.*.*" };
            var rest = new RESTDataQueryCoreV2(queryString, new Dictionary<string, string>());
            var dataQuery = new DataQueryV2Impl(rest, retrievalManager);
            var iterator = dataQuery.StartIterator();
            var dataflowSet = new HashSet<IStructureReference>();
            while (iterator.MoveNext())
            {
                Assert.IsNotNull(dataQuery.Dataflow);
                Assert.IsNotNull(dataQuery.DataStructure);
                dataflowSet.Add(dataQuery.Dataflow.AsReference);
            }

            Assert.AreEqual(2, dataflowSet.Count);
            Assert.IsTrue(dataflowSet.First().HasAgencyId() || dataflowSet.First().HasVersion() ||
                          dataflowSet.First().HasMaintainableId());
        }

        /// <summary>
        /// Gets the SDMX objects.
        /// </summary>
        /// <returns>The <see cref="ISdmxObjects"/>.</returns>
        private ISdmxObjects GetSdmxObjects(string fileName)
        {
            return new FileInfo(fileName).GetSdmxObjects(this._structureParsingManager);
        }
    }
}
