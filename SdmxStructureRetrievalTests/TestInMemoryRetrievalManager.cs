// -----------------------------------------------------------------------
// <copyright file="TestInMemoryRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2015-05-15
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxStructureRetrievalTests
{
    using System.IO;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Rest;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Extension;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// Test unit for <see cref="InMemoryRetrievalManager"/>
    /// </summary>
    [TestFixture]
    public class TestInMemoryRetrievalManager
    {
        private readonly StructureParsingManager _structureParsingManager;

        private readonly IStructureWriterManager _structureWritingManager;

        public TestInMemoryRetrievalManager()
        {
            _structureParsingManager = new StructureParsingManager();
            _structureWritingManager = new StructureWriterManager();
        }

        /// <summary>
        /// Test unit for <see cref="InMemoryRetrievalManager.SaveStructure"/> 
        /// </summary>
        [Test]
        public void TestSaveStructure()
        {
            IDataflowMutableObject dataflow = new DataflowMutableCore() {Id = "TEST_DF", AgencyId = "TEST_AGENCY", DataStructureRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_DSD", "1.0", SdmxStructureEnumType.Dsd)};
            dataflow.AddName("en", "A test DF");
            
            InMemoryRetrievalManager retrievalManager = new InMemoryRetrievalManager();
            Assert.AreEqual(0, retrievalManager.GetMaintainableObjects<IDataflowObject>().Count);
            retrievalManager.SaveStructure(dataflow.ImmutableInstance);
            Assert.AreEqual(1, retrievalManager.GetMaintainableObjects<IDataflowObject>().Count);
        }

        [TestCase(@"tests\v21\structures.xml", "datastructure/SDMXSOURCE/WDI/ALL?references=children")]
        public void TestGetMaintainablesRest(string structureFilePath, string restQuery)
        {
            ISdmxObjects objects = new FileInfo(structureFilePath).GetSdmxObjects(this._structureParsingManager);
            InMemoryRetrievalManager retrievalManager = new InMemoryRetrievalManager(objects);
            ISdmxObjects sdmxObjects = retrievalManager.GetMaintainables(new RESTStructureQueryCore(restQuery));
            Assert.NotNull(sdmxObjects);
            Assert.IsNotEmpty(sdmxObjects.GetAllMaintainables());
        }
    }
}