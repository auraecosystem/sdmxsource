using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class ConceptSchemeSuperObjectBuilderTests
    {
        public ConceptSchemeSuperObjectBuilder CreateSUT()
        {
            return new ConceptSchemeSuperObjectBuilder();
        }


        public class When_building_a_ConceptSchemeSuperObject : ConceptSchemeSuperObjectBuilderTests
        {
            private ISdmxObjectRetrievalManager retrievalManager;

            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.Structures);
            }

            [Test]
            public void Should_create_a_instance_of_ConceptSchemeSuperObject()
            {
                var sut = CreateSUT();
                var conceptSchemeSuperObject = sut.Build(Utils.ConceptScheme, retrievalManager, null);
                conceptSchemeSuperObject.Should().BeOfType<ConceptSchemeSuperObject>();
            }
        }
    }
}