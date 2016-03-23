using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    class CategorisationSuperObjectTests
    {
        private IIdentifiableRetrievalManager retMan;
        private ICategorisationObject categorisation;

        [SetUp]
        public virtual void SetUp()
        {
            retMan = new IdentifiableRetrievalManagerCore(null,new InMemoryRetrievalManager(Utils.Structures));
            categorisation = Utils.Categorisation;
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public CategorisationSuperObject CreateSUT()
        {
            return new CategorisationSuperObject(categorisation,retMan);
        }

        public class When_constructing_a_CategorisationSuperObject : CategorisationSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}