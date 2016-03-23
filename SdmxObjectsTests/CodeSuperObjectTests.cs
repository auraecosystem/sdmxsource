using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class CodeSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            code = Utils.Codelist.Items.First();
        }

        private ICode code;

        public CodeSuperObject CreateSUT()
        {
            return new CodeSuperObject(null, code, new Dictionary<ICode, IList<ICode>>(), null);
        }

        public class When_building_the_CodelistSuperObject : CodeSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_create_the_object()
            {
                var sut = CreateSUT();
            }

            [Test]
            public void Should_have_the_same_id_as_the_ICode()
            {
                var sut = CreateSUT();
                sut.Id.Should().Be(code.Id);
            }
        }
    }
}