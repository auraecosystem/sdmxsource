using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    class CategorySchemeSuperObjectTests
    {
        private ICategorySchemeObject categoryScheme;

        [SetUp]
        public virtual void SetUp()
        {
            categoryScheme = Utils.CategoryScheme;
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public CategorySchemeSuperObject CreateSUT()
        {
            return new CategorySchemeSuperObject(categoryScheme);
        }

        public class When_constructing_a_CategorySchemeSuperObject : CategorySchemeSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}