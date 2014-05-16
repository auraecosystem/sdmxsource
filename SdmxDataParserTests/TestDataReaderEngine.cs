// -----------------------------------------------------------------------
// <copyright file="TestDataReaderEngine.cs" company="Eurostat">
//   Date Created : 2014-05-15
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxDataParserTests
{
    using System.IO;

    using Moq;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Extensions;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// Test unit for <see cref="IDataReaderEngine"/>
    /// </summary>
    [TestFixture]
    public class TestDataReaderEngine
    {
        /// <summary>
        /// The _factory
        /// </summary>
        private readonly IReadableDataLocationFactory _factory;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public TestDataReaderEngine()
        {
            this._factory= new ReadableDataLocationFactory();
        }

        /// <summary>
        /// Test unit for <see cref="IDataReaderEngine"/> 
        /// </summary>
        [TestCase(@"tests\Data\Compact-VersionTwo.xml")]
        [TestCase(@"tests\Data\Compact-VersionTwoPointOne.xml")]
        [TestCase(@"tests\Data\Generic-VersionTwo.xml")]
        [TestCase(@"tests\Data\Generic-VersionTwoPointOne.xml")]
        public void Test(string file)
        {
            IDataStructureObject dsd = BuildDsd();
            using (var sourceData = this._factory.GetReadableDataLocation(new FileInfo(file)))
            {
                var factory = Mock.Of<IDataReaderFactory>(readerFactory => readerFactory.GetDataReaderEngine(sourceData, dsd, null) == Mock.Of<IDataReaderEngine>());
                var dataReaderEngine = factory.GetDataReaderEngine(sourceData, dsd, null);
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.AreEqual("A", dataReaderEngine.CurrentKey.GetKeyValue("STS_ACTIVITY"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                Assert.AreEqual("2005-Q1", dataReaderEngine.CurrentObservation.ObsTime);
            }
        }


        private static IDataStructureObject BuildDsd()
        {
            IDataStructureMutableObject dsdMutableObject = new DataStructureMutableCore()
                                                               {
                                                                   AgencyId = "TEST",
                                                                   Id = "TEST_DSD",
                                                                   Version =  "1.0"
                                                               };
            dsdMutableObject.AddName("en", "Test data");

            //  FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(new StructureReferenceImpl(agencyId:"TEST",maintainableId:"TEST_CS", version:"1.0",targetStructureEnum: SdmxStructureEnumType.Concept, identfiableIds: "FREQ"), new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(new StructureReferenceImpl(agencyId: "TEST", maintainableId: "TEST_CS", version: "1.0", targetStructureEnum: SdmxStructureEnumType.Concept, identfiableIds: "ADJUSTMENT"), new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(new StructureReferenceImpl(agencyId: "TEST", maintainableId: "TEST_CS", version: "1.0", targetStructureEnum: SdmxStructureEnumType.Concept, identfiableIds: "STS_ACTIVITY"), new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new DimensionMutableCore()
                    {
                        ConceptRef =
                            new StructureReferenceImpl(
                            agencyId: "TEST",
                            maintainableId: "TEST_CS",
                            version: "1.0",
                            targetStructureEnum: SdmxStructureEnumType.Concept,
                            identfiableIds: "TIME_PERIOD"),
                        TimeDimension = true
                    });

            dsdMutableObject.AddPrimaryMeasure(
                new StructureReferenceImpl(agencyId: "TEST", maintainableId: "TEST_CS", version: "1.0", targetStructureEnum: SdmxStructureEnumType.Concept, identfiableIds: "OBS_VALUE"));

            var attributeMutableObject = dsdMutableObject.AddAttribute(new StructureReferenceImpl(agencyId: "TEST", maintainableId: "TEST_CS", version: "1.0", targetStructureEnum: SdmxStructureEnumType.Concept, identfiableIds: "DECIMALS"), new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.DimensionGroup;
            attributeMutableObject.DimensionReferences.AddAll(new [] {"FREQ", "ADJUSTMENT", "STS_ACTIVITY"});
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }
        
    }
}