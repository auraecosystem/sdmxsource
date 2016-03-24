using System;
using System.Linq;
using System.Text;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxObjectsTests
{
    [TestFixture]
    class PrimaryMeasureSuperObjectTests
    {
        private IPrimaryMeasure primaryMeasure;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            primaryMeasure = Utils.DataStructure.PrimaryMeasure;
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
        }

        public PrimaryMeasureSuperObject CreateSUT()
        {
            return new PrimaryMeasureSuperObject(primaryMeasure, codelist, concept);
        }

        public class When_constructing_a_PrimaryMeasureSuperObject : PrimaryMeasureSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}
    