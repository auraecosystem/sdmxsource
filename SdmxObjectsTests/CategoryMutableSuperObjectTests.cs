using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;

namespace SdmxObjectsTests
{
    [TestFixture]
    class CategoryMutableSuperObjectTests
    {
        private ICategoryObject categorisation;
        private ICategorySchemeSuperObject catScheme;
        private ICategorySuperObject parent;
        private ICategorySchemeMutableSuperObject categorySchemeSuperObject;
        private ICategorySuperObject _categorySuperObject;

        [SetUp]
        public virtual void SetUp()
        {
            categorisation = Utils.Category;
            catScheme = new CategorySchemeSuperObject(Utils.CategoryScheme);
            categorySchemeSuperObject = new CategorySchemeMutableSuperObject(catScheme);
            _categorySuperObject = new CategorySuperObject(catScheme, categorisation, parent);
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public CategoryMutableSuperObject CreateSUT()
        {
            
            return new CategoryMutableSuperObject(categorySchemeSuperObject,_categorySuperObject,null);
        }

        public class When_constructing_a_CategorySuperObject : CategoryMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_children_as_the_original_ICategoryObject()
            {
                var sut = CreateSUT();
                sut.Children.Should().OnlyContain(y => _categorySuperObject.Children.ToList().Exists(x => y.Id == x.Id));
            }
        }
    }
}