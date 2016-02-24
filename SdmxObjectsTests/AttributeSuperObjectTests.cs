using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class AttributeSuperObjectTests
    {
        private IAttributeObject attribute;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            attribute = Utils.DataStructure.Attributes.FirstOrDefault();
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
        }

        public AttributeSuperObject CreateSUT()
        {
            return new AttributeSuperObject(attribute, codelist, concept);
        }

        public class When_constructing_a_AttributeSuperObject : AttributeSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_values_for_properties_as_the_original_IAttributeObject()
            {
                var dimensionSuperObject = CreateSUT();
                dimensionSuperObject.AssignmentStatus.Should().Be(attribute.AssignmentStatus);
                dimensionSuperObject.AttachmentGroup.Should().Be(attribute.AttachmentGroup);
                dimensionSuperObject.AttachmentLevel.Should().Be(attribute.AttachmentLevel);
                dimensionSuperObject.DimensionReferences.Should().BeSameAs(attribute.DimensionReferences);
                dimensionSuperObject.Mandatory.Should().Be(attribute.Mandatory);
                dimensionSuperObject.PrimaryMeasureReference.Should().Be(attribute.PrimaryMeasureReference);
            }
        }
    }
}