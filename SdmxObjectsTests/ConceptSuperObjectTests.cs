using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class ConceptSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            concept = Utils.ConceptScheme.Items.FirstOrDefault();
            codelist = new CodelistSuperObject(Utils.Codelist);
        }

        private IConceptObject concept;
        private ICodelistSuperObject codelist;

        public ConceptSuperObject CreateSUT()
        {
            return new ConceptSuperObject(concept, codelist);
        }


        public class When_constructing_a_ConceptSuperObject : ConceptSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}