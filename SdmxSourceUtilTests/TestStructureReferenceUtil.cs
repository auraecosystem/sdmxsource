using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxSourceUtilTests
{
    public class TestStructureReferenceUtil
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestCase("*", "*", true)]
        [TestCase("E*", "ESTAT", true)]
        [TestCase("ESTAT", "E*", true)]
        [TestCase("ESTAT", "ESTAT", true)]
        [TestCase("", "", true)]
        [TestCase("ESTAT", "OECD", false)]
        public void TestIsMatchString(string first, string second, bool expectedResult)
        {
            Assert.AreEqual(expectedResult, StructureReferenceUtil.IsMatchWithWildcards(first, second));
        }

        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=SDMXSOURCE:WDI(1.0)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=SDMXSOURCE:WDI(1.0)", true)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=SDMXSOURCE:WDI(1.0)", false)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0-draft)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0-draft)", true)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0-draft)", "urn:sdmx:org.sdmx.infomodel.datastructure.Dataflow=TEST_AGENCY:TEST_ID(1.0.0-draft)", false)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0-draft)", true)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0-draft)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0)", true)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(~)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1.0.0)", true)]
        [TestCase("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(1+.0.0)", "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TEST_AGENCY:TEST_ID(2.0.0)", true)]
        public void TestIsMatchUrn(string first, string second, bool expectedResult)
        {
            Assert.AreEqual(expectedResult, StructureReferenceUtil.IsMatchWithWildcards(new StructureReferenceImpl(first), new StructureReferenceImpl(second)));
        }
    }
}