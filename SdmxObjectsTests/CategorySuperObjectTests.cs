using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;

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

            [Test]
            public void Should_have_the_same_children_as_the_original_ICategoryObject()
            {
                var sut = CreateSUT();
                sut.Children.Should().OnlyContain(y => categorisation.Items.ToList().Exists(x => y.Id == x.Id));
            }
        }
    }
}