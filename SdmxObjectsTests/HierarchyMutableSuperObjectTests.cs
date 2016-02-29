using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class HierarchyMutableSuperObjectTests
    {
        private IHierarchicalCodelistObject hcl;
        private IHierarchy hierarchyBean;
        private IHierarchicalCodelistSuperObject itemScheme;
        private List<ICodelistObject> codelists;

        [SetUp]
        public virtual void SetUp()
        {
            hcl = Utils.HierarchicalCodelist;
            codelists = Utils.CodelistsForHierarchical;
            itemScheme = new HierarchicalCodelistSuperObject(hcl, codelists);
            hierarchyBean = hcl.Hierarchies.FirstOrDefault();
        }

        public HierarchyMutableSuperObject CreateSUT()
        {
            return new HierarchyMutableSuperObject(new HierarchySuperObject(hierarchyBean, itemScheme, codelists));
        }

        public class When_constructing_a_HierarchicalCodelistSuperObject : HierarchyMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_contain_the_original_HierarchicalCodeObjects()
            {
                var sut = CreateSUT();

                foreach (var item in hierarchyBean.HierarchicalCodeObjects)
                {
                    sut.CodeRefs.Should().Contain(x => x.Id == item.Id);
                }
            }
        }
    }
}