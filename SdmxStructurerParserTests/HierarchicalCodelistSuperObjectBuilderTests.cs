using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class HierarchicalCodelistSuperObjectBuilderTests
    {
        public HierarchicalCodelistSuperObjectBuilder CreateSUT()
        {
            return new HierarchicalCodelistSuperObjectBuilder();
        }


        public class When_building_a_HierarchicalCodelistSuperObjectBuilder : HierarchicalCodelistSuperObjectBuilderTests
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
                _identifiableRetrievalManagerCore = new IdentifiableRetrievalManagerCore(null, new InMemoryRetrievalManager(sdmxObjectsImpl));
            }

            [Test]
            public void Should_create_a_instance_of_HierarchicalCodelistSuperObjectBuilder()
            {
                var sut = CreateSUT();
                var dataflowSuperObject = sut.Build(Utils.HierarchicalCodelist, _identifiableRetrievalManagerCore);
                dataflowSuperObject.Should().BeOfType<HierarchicalCodelistSuperObject>();
            }
        }
    }
}