using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class CodelistMutableSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            codelist = Utils.Codelist;
            _codelistSuperObject = new CodelistSuperObject(codelist);
        }

        private ICodelistObject codelist;
        private CodelistSuperObject _codelistSuperObject;

        public CodelistMutableSuperObject CreateSUT()
        {
           
            return new CodelistMutableSuperObject(_codelistSuperObject);
        }

        public class When_building_the_CodelistMutableSuperObject : CodelistMutableSuperObjectTests
        {
            [Test]
            public void Should_have_the_same_number_of_codes_without_parent_as_the_initial_CodelistSuperObject()
            {
                var sut = CreateSUT();
                sut.Codes.Should().OnlyContain(x => _codelistSuperObject.Codes.ToList().Exists(y => y.Id == x.Id));
            }
        }
    }
}