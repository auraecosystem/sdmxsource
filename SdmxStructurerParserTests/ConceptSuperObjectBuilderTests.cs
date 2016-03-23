using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class ConceptSuperObjectBuilderTests
    {
        public ConceptSuperObjectBuilder CreateSUT()
        {
            return new ConceptSuperObjectBuilder();
        }


        public class When_building_a_ConceptSuperObject : ConceptSuperObjectBuilderTests
        {
            private ISdmxObjectRetrievalManager retrievalManager;

            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.Structures);
            }

            [Test]
            public void Should_create_a_instance_of_ConceptSuperObject()
            {
                var sut = CreateSUT();
                var conceptSuperObject = sut.Build(Utils.ConceptScheme.Items.FirstOrDefault(), retrievalManager, null);
                conceptSuperObject.Should().BeOfType<ConceptSuperObject>();
            }
        }
    }
}