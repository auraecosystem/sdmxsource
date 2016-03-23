using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class DimensionSuperObjectBuilderTests
    {
        public DimensionSuperObjectBuilder CreateSUT()
        {
            return new DimensionSuperObjectBuilder();
        }


        public class When_building_a_DimensionSuperObject : DimensionSuperObjectBuilderTests
        {
            private ISdmxObjectRetrievalManager retrievalManager;

            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.Structures);
            }

            [Test]
            public void Should_create_a_instance_of_DimensionSuperObject()
            {
                var sut = CreateSUT();
                var dataflowSuperObject = sut.Build(Utils.DataStructure.DimensionList.Dimensions.FirstOrDefault(), retrievalManager, null);
                dataflowSuperObject.Should().BeOfType<DimensionSuperObject>();
            }
        }
    }
}