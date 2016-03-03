using System.Collections.Generic;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class ConceptSchemeSuperObjectTests
    {
        private IConceptSchemeObject conceptSchemeType;
        private IDictionary<IConceptObject, ICodelistSuperObject> representations;

        [SetUp]
        public virtual void SetUp()
        {
            conceptSchemeType = Utils.ConceptScheme;
            representations = new Dictionary<IConceptObject, ICodelistSuperObject>();
            foreach (var conceptObject in conceptSchemeType.Items)
            {
                representations.Add(conceptObject,new CodelistSuperObject(Utils.Codelist));
            }
        }

        public ConceptSchemeSuperObject CreateSUT()
        {
            return new ConceptSchemeSuperObject(conceptSchemeType,representations);
        }


        public class When_constructing_a_ConceptSchemeSuperObject : ConceptSchemeSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}