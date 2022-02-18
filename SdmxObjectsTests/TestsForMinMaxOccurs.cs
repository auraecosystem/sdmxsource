using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class TestsForMinMaxOccurs
    {
        private IDataStructureMutableObject BuildTestDataStructureMutableBean()
        {
            IDataStructureMutableObject dsd = new DataStructureMutableCore();
            // Mandatory information
            // agency
            dsd.AgencyId = "EXAMPLE";
            // id
            dsd.Id = "TEST_ID";
            // version
            dsd.Version = "1.0";
            // a name
            dsd.AddName("en", "Mandatory name");
            // a dimension
            dsd.AddDimension(
                new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "FREQ"),
                new StructureReferenceImpl("EXAMPLE", "CL_FREQ", "1.0.0", SdmxStructureEnumType.CodeList)
                );

            return dsd;
        }

        [TestCase(1)]
        [TestCase(2)]
        public void AddMeasureSameMinMaxOccurs(int occurs)
        {
            var dsd = BuildTestDataStructureMutableBean();
            var measure = new MeasureMutableCore();
            measure.Id = "MEASURE1";
            measure.Usage = UsageType.Mandatory;
            var representation = BuildMutableRepresentationWithTextFormat();
            representation.MinOccurs = occurs;
            representation.MaxOccurs = new FiniteOccurenceObjectCore(occurs);
            measure.Representation = representation;
            measure.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "MEASURE1");
            dsd.AddMeasure(measure);
            var immutable = dsd.ImmutableInstance;

            Assert.AreEqual(occurs, immutable.Measures.First().MinOccurs);
            Assert.AreEqual(occurs, immutable.Measures.First().MaxOccurs.Occurrences);
            Assert.IsFalse(immutable.Measures.First().MaxOccurs.IsUnbounded);
        }

        [Test]
        public void AddMeasureDifferentMinMaxOccurs()
        {
            var dsd = BuildTestDataStructureMutableBean();
            var measure = new MeasureMutableCore();
            measure.Id = "MEASURE1";
            measure.Usage = UsageType.Mandatory;
            var representation = BuildMutableRepresentationWithTextFormat();
            representation.MinOccurs = 2;
            representation.MaxOccurs = new FiniteOccurenceObjectCore(3);
            measure.Representation = representation;
            measure.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "MEASURE1");
            dsd.AddMeasure(measure);
            var immutable = dsd.ImmutableInstance;

            Assert.AreEqual(2, immutable.Measures.First().MinOccurs);
            Assert.IsFalse(immutable.Measures.First().MaxOccurs.IsUnbounded);
            Assert.AreEqual(3, immutable.Measures.First().MaxOccurs.Occurrences);

        }

        [Test]
        public void AddMeasureMinGreaterThanMaxOccurs()
        {
            var dsd = BuildTestDataStructureMutableBean();
            var measure = new MeasureMutableCore();
            measure.Id = "MEASURE1";
            measure.Usage = UsageType.Mandatory;
            var representation = BuildMutableRepresentationWithTextFormat();
            representation.MinOccurs = 4;
            representation.MaxOccurs = new FiniteOccurenceObjectCore(3);
            measure.Representation = representation;
            measure.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "MEASURE1");
            dsd.AddMeasure(measure);


            Assert.Throws<SdmxException>(()=> { var immutable = dsd.ImmutableInstance; });
        }

        [Test]
        public void TestAttributeSettingUnboundedMaxOccurs()
        {
            var dsd = BuildTestDataStructureMutableBean();
            var attribute = BuildAttributeMutable();
            var representation = BuildMutableRepresentationWithTextFormat();
            dsd.AttributeList = new AttributeListMutableCore();
            representation.MinOccurs = 2;
            representation.MaxOccurs = new UnboundedOccurenceObjectCore();
            attribute.Representation = representation;
            attribute.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "MEASURE1");
            dsd.AddAttribute(attribute);
            var immutable = dsd.ImmutableInstance;

            Assert.IsTrue(immutable.GetAttribute("UNIT").MaxOccurs.IsUnbounded);
            Assert.Throws<SdmxSemmanticException>(() => { var occurs = immutable.GetAttribute("UNIT").MaxOccurs.Occurrences; });
           
        }

        [Test]
        public void TestAttributeDefaultMaxOccurs()
        {
            var dsd = BuildTestDataStructureMutableBean();
            var attribute = BuildAttributeMutable();
            dsd.AttributeList = new AttributeListMutableCore();
            dsd.AddAttribute(attribute);
            var immutable = dsd.ImmutableInstance;

            Assert.IsFalse(immutable.GetAttribute("UNIT").MaxOccurs.IsUnbounded);
            Assert.AreEqual(1, immutable.GetAttribute("UNIT").MaxOccurs.Occurrences);
        }

        [Test]
        public void TestDeepEquals()
        {
            TestDeepEquals(new FiniteOccurenceObjectCore(4), new FiniteOccurenceObjectCore(4), 1, 1, true);
            TestDeepEquals(FiniteOccurenceObjectCore.DefaultValue, FiniteOccurenceObjectCore.DefaultValue, 1, 1, true);
            TestDeepEquals(UnboundedOccurenceObjectCore.Instance, UnboundedOccurenceObjectCore.Instance, 1, 1, true);
            TestDeepEquals(null, null, 1, 1, true);

            //make sure that deep equals fails if either one of the min/max occurs are different
            TestDeepEquals(new FiniteOccurenceObjectCore(2), new FiniteOccurenceObjectCore(4), 1, 1, false);
            TestDeepEquals(new FiniteOccurenceObjectCore(4), new FiniteOccurenceObjectCore(4), 2, 3, false);
            TestDeepEquals(UnboundedOccurenceObjectCore.Instance, new FiniteOccurenceObjectCore(2), 1, 1, false);
        }

        private void TestDeepEquals(IOccurenceObject maxOccurs1,IOccurenceObject maxOccurs2,int minOccurs1,int minOccurs2, bool expectedResult)
        {
            var dsd = BuildTestDataStructureMutableBean();
            dsd.AttributeList = new AttributeListMutableCore();
            var attribute = BuildAttributeMutable();
            var representation = BuildMutableRepresentationWithTextFormat();

            representation.MinOccurs = minOccurs1;
            representation.MaxOccurs = maxOccurs1;

            attribute.Representation = representation;
            dsd.AddAttribute(attribute);
            var immutable = dsd.ImmutableInstance;


            var dsd2 = BuildTestDataStructureMutableBean();
            dsd2.AttributeList = new AttributeListMutableCore();
            var attribute2 = BuildAttributeMutable();
            var representation2 = BuildMutableRepresentationWithTextFormat();

            representation2.MinOccurs = minOccurs2;
            representation2.MaxOccurs = maxOccurs2;

            attribute2.Representation = representation2;
            dsd2.AddAttribute(attribute2);
            var immutable2 = dsd2.ImmutableInstance;

            Assert.AreEqual(expectedResult, immutable.DeepEquals(immutable2, true));
        }

        private RepresentationMutableCore BuildMutableRepresentationWithTextFormat()
        {
            var representationMutableBean = new RepresentationMutableCore();
            var textFormat = new TextFormatMutableCore();
            textFormat.TextType = TextType.GetFromEnum(TextEnumType.String);
            representationMutableBean.TextFormat = textFormat;

            return representationMutableBean;
        }

        public AttributeMutableCore BuildAttributeMutable()
        {
            AttributeMutableCore unit = new AttributeMutableCore();
            unit.Id = "UNIT";
            unit.AttachmentLevel = AttributeAttachmentLevel.DataSet;
            unit.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "UNIT");
            return unit;
        }
        
    }
}
