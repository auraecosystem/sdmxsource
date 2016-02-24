using System.Linq;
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
    public class DimensionSuperObjectTests
    {
        private IDimension dimension;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            dimension = Utils.DataStructure.DimensionList.Dimensions.FirstOrDefault();
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(),codelist);
        }

        public DimensionSuperObject CreateSUT()
        {
            return new DimensionSuperObject(dimension, codelist, concept,null);
        }

        public class When_constructing_a_DimensionSuperObject : DimensionSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_values_for_properties_as_the_original_IDimension()
            {
                var dimensionSuperObject = CreateSUT();
                dimensionSuperObject.TimeDimension.Should().Be(dimension.TimeDimension);
                dimensionSuperObject.FrequencyDimension.Should().Be(dimension.FrequencyDimension);
                dimensionSuperObject.MeasureDimension.Should().Be(dimension.MeasureDimension);
            }
        }
    }
}