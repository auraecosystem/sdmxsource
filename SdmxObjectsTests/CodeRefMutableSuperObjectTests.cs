using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class CodeRefMutableSuperObjectTests
    {
        private IHierarchicalCodelistObject hcl;
        private IHierarchy hierarchyBean;
        private List<ICodelistObject> codelists;
        private IHierarchicalCode _originalCode;

        [SetUp]
        public virtual void SetUp()
        {
            hcl = Utils.HierarchicalCodelist;
            codelists = Utils.CodelistsForHierarchical;
            hierarchyBean = hcl.Hierarchies.FirstOrDefault();
            _originalCode = hierarchyBean.HierarchicalCodeObjects.FirstOrDefault();

        }

        public CodeRefMutableSuperObject CreateSUT()
        {
            
            return new CodeRefMutableSuperObject(new CodeRefSuperObject(hierarchyBean, _originalCode, codelists));
        }

        public class When_constructing_a_CodeRefSuperObject : CodeRefMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_code_with_id_the_same_as_original_HierarchicalCode()
            {
                var sut = CreateSUT();
                sut.Code.Id.Should().Be(_originalCode.Id);
            }

            [Test]
            public void Should_have_codeRefs_the_same_as_original_HierarchicalCode()
            {
                var sut = CreateSUT();
                foreach (var item in _originalCode.CodeRefs)
                {
                    sut.CodeRefs.Should().Contain(x => x.Id == item.Id);
                }

            }
        }
    }
}