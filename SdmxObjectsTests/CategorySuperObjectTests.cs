using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    class CategorySuperObjectTests
    {
        private ICategoryObject categorisation;
        private ICategorySchemeSuperObject catScheme;
        private ICategorySuperObject parent;

        [SetUp]
        public virtual void SetUp()
        {
            categorisation = Utils.Category;
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public CategorySuperObject CreateSUT()
        {
            return new CategorySuperObject(catScheme,categorisation,parent);
        }

        public class When_constructing_a_CategorySuperObject : CategorySuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}