using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class HierarchySuperObjectTests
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
            itemScheme = new HierarchicalCodelistSuperObject(hcl,codelists);
            hierarchyBean = hcl.Hierarchies.FirstOrDefault();
        }

        public HierarchySuperObject CreateSUT()
        {
            return new HierarchySuperObject(hierarchyBean,itemScheme,codelists);
        }

        public class When_constructing_a_HierarchySuperObject : HierarchySuperObjectTests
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
                    sut.Codes.Should().Contain(x => x.Id == item.Id);
                }
            }
        } 
    }
}