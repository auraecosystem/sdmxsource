using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.CategoryScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    class CategorySchemeMutableSuperObjectTests
    {
        private ICategorySchemeObject categoryScheme;
        private CategorySchemeSuperObject _categorySchemeSuperObject;

        [SetUp]
        public virtual void SetUp()
        {
            categoryScheme = Utils.CategoryScheme;
            _categorySchemeSuperObject = new CategorySchemeSuperObject(categoryScheme);
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public CategorySchemeMutableSuperObject CreateSUT()
        {
            
            return new CategorySchemeMutableSuperObject(_categorySchemeSuperObject);
        }

        public class When_constructing_a_CategorySchemeMutableSuperObject : CategorySchemeMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_contain_the_categories_from_the_original_CategorySchemeSuperObject()
            {
                var sut = CreateSUT();
                sut.Categories.Should().OnlyContain(y=>_categorySchemeSuperObject.Categories.ToList().Exists(x=>x.Id == y.Id));
            }
        }
    }
}