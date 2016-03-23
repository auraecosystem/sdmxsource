using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Process;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class ProcessStepSuperBeanBuilderTests
    {
        public ProcessStepSuperBeanBuilder CreateSUT()
        {
            return new ProcessStepSuperBeanBuilder();
        }


        public class When_building_a_ProcessStepSuperBeanBuilder : ProcessStepSuperBeanBuilderTests
        {
            private IdentifiableRetrievalManagerCore _identifiableRetrievalManagerCore;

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
                var processStepSuperObject = sut.Build(Utils.ProcessSteps.FirstOrDefault(), _identifiableRetrievalManagerCore);
                processStepSuperObject.Should().BeOfType<ProcessStepSuperObject>();
            }
        }
    }
}