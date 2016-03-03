using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;

namespace SdmxStructureParserTests
{
    [TestFixture]
    internal class ProvisionSuperObjectBuilderTests
    {
        public ProvisionSuperObjectBuilder CreateSUT()
        {
            return new ProvisionSuperObjectBuilder();
        }


        public class When_building_a_ProvisionSuperObjectBuilder : ProvisionSuperObjectBuilderTests
        {
            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.StructuresForProvisionAgreement);
            }

            private InMemoryRetrievalManager retrievalManager;

            [Test]
            public void Should_create_a_instance_of_ProvisionAgreementSuperObject()
            {
                var sut = CreateSUT();
                var inputOutputSuperObject = sut.Build(Utils.ProvisionAgreement, retrievalManager, null);
                inputOutputSuperObject.Should().BeOfType<ProvisionAgreementSuperObject>();
            }
        }
    }
}