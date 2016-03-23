using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class HierarchicalCodelistSuperObjectTests
    {
        private IHierarchicalCodelistObject hcl;
        private List<ICodelistObject> referencedCodelists;

        [SetUp]
        public virtual void SetUp()
        {
            hcl = Utils.HierarchicalCodelist;
            referencedCodelists = Utils.CodelistsForHierarchical;
        }

        public HierarchicalCodelistSuperObject CreateSUT()
        {
            return new HierarchicalCodelistSuperObject(hcl,referencedCodelists);
        }

        public class When_constructing_a_HierarchicalCodelistSuperObject : HierarchicalCodelistSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_contain_the_original_HierarchicalCodelistObject()
            {
                var sut = CreateSUT();

                foreach (var item in hcl.Hierarchies)
                {
                    sut.Hierarchies.Should().Contain(x => x.Id == item.Id);
                }
            }
        }
    }
}