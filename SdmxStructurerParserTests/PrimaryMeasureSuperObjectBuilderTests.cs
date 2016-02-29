using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class PrimaryMeasureSuperObjectBuilderTests
    {
        public PrimaryMeasureSuperObjectBuilder CreateSUT()
        {
            return new PrimaryMeasureSuperObjectBuilder();
        }


        public class When_building_a_PrimaryMeasureSuperObjectBuilder : PrimaryMeasureSuperObjectBuilderTests
        {
            private ISdmxObjectRetrievalManager retrievalManager;

            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.Structures);
            }

            [Test]
            public void Should_create_a_instance_of_PrimaryMeasureSuperObject()
            {
                var sut = CreateSUT();
                var dataflowSuperObject = sut.Build(Utils.DataStructure.PrimaryMeasure,retrievalManager,null);
                dataflowSuperObject.Should().BeOfType<PrimaryMeasureSuperObject>();
            }
        }
    }
}