using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;

namespace SdmxStructureParserTests
{
    [TestFixture]
    internal class RegistrationSuperObjectBuilderTests
    {
        public RegistrationSuperObjectBuilder CreateSUT()
        {
            return new RegistrationSuperObjectBuilder();
        }


        public class When_building_a_RegistrationSuperObjectBuilder : RegistrationSuperObjectBuilderTests
        {
            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.StructuresForProvisionAgreement);
            }

            private InMemoryRetrievalManager retrievalManager;

            [Test]
            public void Should_create_a_instance_of_RegistrationSuperObject()
            {
                var sut = CreateSUT();
                var inputOutputSuperObject = sut.Build(Utils.Registration, retrievalManager, null);
                inputOutputSuperObject.Should().BeOfType<RegistrationSuperObject>();
            }
        }
    }
}