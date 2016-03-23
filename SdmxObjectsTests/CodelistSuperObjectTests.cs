using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class CodelistSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            codelist = Utils.Codelist;
        }

        private ICodelistObject codelist;

        public CodelistSuperObject CreateSUT()
        {
            return new CodelistSuperObject(codelist);
        }

        public class When_building_the_CodelistSuperObject : CodelistSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_get_a_code_by_id()
            {
                var sut = CreateSUT();
                sut.GetCodeByValue(codelist.Items.First().Id).Should().NotBeNull();
            }

            [Test]
            public void Should_have_the_same_number_of_codes_without_parent_as_the_initial_codelist()
            {
                var sut = CreateSUT();
                sut.Codes.Should().HaveCount(codelist.Items.Count(c => c.ParentCode == null));
            }
        }
    }
}