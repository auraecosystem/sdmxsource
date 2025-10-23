using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;

namespace SdmxStructureParserTests
{
    public class TestFinalCodelistv21
    {
        /// <summary>
        /// 
        /// </summary>
        [TestCase("tests/v21/Structure/cl_no_final_1_3.xml")]
        [TestCase("tests/v21/Structure/cl_no_final_2.3.0.xml")]
        public void ShouldRemainNonFinal(string testFile)
        {
            var dataLocation = new FileReadableDataLocation(testFile);
            StructureParsingManager structureParsingManager = new StructureParsingManager();
            var sdmxObjects = structureParsingManager.ParseStructures(dataLocation).GetStructureObjects(false);
            Assert.That(sdmxObjects.Codelists.All(codelist => !codelist.IsFinal.IsTrue));
        }
    }
}