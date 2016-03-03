using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class InputOutputSuperObjectBuilderTests
    {
        public InputOutputSuperObjectBuilder CreateSUT()
        {
            return new InputOutputSuperObjectBuilder();
        }


        public class When_building_a_InputOutputSuperObjectBuilder : InputOutputSuperObjectBuilderTests
        {
            private IdentifiableRetrievalManagerCore _identifiableRetrievalManagerCore;
            private IInputOutputObject inputOutput;

            [SetUp]
            public void SetUp()
            {
                var sdmxObjectsImpl = new SdmxObjectsImpl();
                foreach (var codelistObject in Utils.CodelistsForHierarchical)
                {
                    sdmxObjectsImpl.AddCodelist(codelistObject);
                }
                _identifiableRetrievalManagerCore = new IdentifiableRetrievalManagerCore(null, new InMemoryRetrievalManager(Utils.Structures));
            }

            [Test]
            public void Should_create_a_instance_of_ProcessStepSuperObject()
            {
                var sut = CreateSUT();
                var inputOutputSuperObject = sut.Build(Utils.ProcessSteps.FirstOrDefault().Input.FirstOrDefault(), _identifiableRetrievalManagerCore);
                inputOutputSuperObject.Should().BeOfType<InputOutputSuperObject>();
            }
        }
    }
}