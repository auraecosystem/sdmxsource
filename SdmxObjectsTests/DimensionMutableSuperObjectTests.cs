using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class DimensionMutableSuperObjectTests
    {
        private IDimension dimension;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            dimension = Utils.DataStructure.DimensionList.Dimensions.FirstOrDefault();
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
        }

        public DimensionMutableSuperObject CreateSUT()
        {
            return new DimensionMutableSuperObject(new DimensionSuperObject(dimension, codelist, concept, null));
        }

        public class When_constructing_a_DimensionSuperObject : DimensionMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_values_for_properties_as_the_original_DimensionSuperObject()
            {
                var dimensionSuperObject = CreateSUT();
                dimensionSuperObject.FrequencyDimension.Should().Be(dimension.FrequencyDimension);
                dimensionSuperObject.MeasureDimension.Should().Be(dimension.MeasureDimension);
            }
        }
    }
}