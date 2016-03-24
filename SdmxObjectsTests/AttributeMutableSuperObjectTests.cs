using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class AttributeMutableSuperObjectTests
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

        public AttributeMutableSuperObject CreateSUT()
        {
            return new AttributeMutableSuperObject(new AttributeSuperObject(attribute, codelist, concept));
        }

        public class When_constructing_a_AttributeMutableSuperObject : AttributeMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_values_for_properties_as_the_original_AttributeSuperObject()
            {
                var dimensionSuperObject = CreateSUT();
                dimensionSuperObject.AssignmentStatus.Should().Be(attribute.AssignmentStatus);
                dimensionSuperObject.AttachmentGroup.Should().Be(attribute.AttachmentGroup);
                dimensionSuperObject.Mandatory.Should().Be(attribute.Mandatory);
            }
        }
    }
}