using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class HierarchicalCodelistMutableSuperObjectTests
    {
        private IHierarchicalCodelistObject hcl;
        private List<ICodelistObject> referencedCodelists;

        [SetUp]
        public virtual void SetUp()
        {
            hcl = Utils.HierarchicalCodelist;
            referencedCodelists = Utils.CodelistsForHierarchical;
        }

        public HierarchicalCodelistMutableSuperObject CreateSUT()
        {
            return new HierarchicalCodelistMutableSuperObject(new HierarchicalCodelistSuperObject(hcl, referencedCodelists));
        }

        public class When_constructing_a_HierarchicalCodelistSuperObject : HierarchicalCodelistMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_contain_the_original_HierarchicalCodelistSuperObject()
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