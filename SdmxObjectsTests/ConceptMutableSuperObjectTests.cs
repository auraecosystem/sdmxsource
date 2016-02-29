using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class ConceptMutableSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            concept = Utils.ConceptScheme.Items.FirstOrDefault();
            codelist = new CodelistSuperObject(Utils.Codelist);
        }

        private IConceptObject concept;
        private ICodelistSuperObject codelist;

        public ConceptMutableSuperObject CreateSUT()
        {
            return new ConceptMutableSuperObject(new ConceptSuperObject(concept, codelist));
        }


        public class When_constructing_a_ConceptMutableSuperObject : ConceptMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}